using Abp.Application.Services.Dto;
using Facade;
using Microsoft.EntityFrameworkCore;
using Sjc.Application.WhsWarehouse.Dto;
using SjcEBooking.Application;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sjc.Application.WhsWarehouse
{
    public class WhsWarehouseApplication : SjcEBookingApplicationBase, IWhsWarehouseApplication
    {
        #region 依赖注入
        private readonly IWhsWarehouseRepository _warehouseRepository;
        private readonly IWhsWarehouseDeptRepository _warehouseDeptRepository;
        private readonly ISysDeptRepository _sysDeptRepository;
        private readonly ISessionManager _sessionManager;
        private readonly IRepositoryService _repositoryService;

        public WhsWarehouseApplication(IWhsWarehouseRepository warehouseRepository,
        IWhsWarehouseDeptRepository warehouseDeptRepository,
        ISysDeptRepository sysDeptRepository,
        ISessionManager sessionManager,
        IRepositoryService repositoryService)
        {
            _warehouseRepository = warehouseRepository;
            _warehouseDeptRepository = warehouseDeptRepository;
            _sysDeptRepository = sysDeptRepository;
            _sessionManager = sessionManager;
            _repositoryService = repositoryService;
        }
        #endregion

        #region 查询分页

        /// <summary>
        /// Warehouse 分页列表
        /// 只返回当前用户部门关联的 Warehouse
        /// </summary>
        public async Task<PagedResultDto<WhsWarehouseOutput>> PageWhsWarehouse(WhsWarehouseQueryInput input)
        {
            input ??= new WhsWarehouseQueryInput();
            input.filters ??= new List<QueryFilterDto>();

            //var userSession = await _sessionManager.UserSession();

            //if (userSession == null || string.IsNullOrWhiteSpace(userSession.dept_pk))
            //{
            //    throw new AppException("Current user department can not be empty.");
            //}

            //var deptPk = userSession.dept_pk.Trim();

            var warehousePkQuery = _warehouseDeptRepository
                .GetAllReadonly()
                //.Where(x => x.dept_pk != null && x.dept_pk == deptPk)
                .Select(x => x.warehouse_pk);

            var query = _warehouseRepository.GetAllReadonly().Where(x => x.pk != null && warehousePkQuery.Contains(x.pk));

            foreach (var item in input.filters)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.key))
                    continue;

                var key = item.key.Trim();

                bool isCreationTimeField = key == nameof(WHS_WAREHOUSE.CreationTime);

                bool isWarehouseTypeField = key == nameof(WHS_WAREHOUSE.warehouse_type);

                bool isStringField = key == nameof(WHS_WAREHOUSE.warehouse_code)
                    || key == nameof(WHS_WAREHOUSE.warehouse_name)
                    || key == nameof(WHS_WAREHOUSE.short_name)
                    || key == nameof(WHS_WAREHOUSE.country_code)
                    || key == nameof(WHS_WAREHOUSE.province)
                    || key == nameof(WHS_WAREHOUSE.city)
                    || key == nameof(WHS_WAREHOUSE.district)
                    || key == nameof(WHS_WAREHOUSE.detail_address)
                    || key == nameof(WHS_WAREHOUSE.zip_code)
                    || key == nameof(WHS_WAREHOUSE.port_code)
                    || key == nameof(WHS_WAREHOUSE.customs_code)
                    || key == nameof(WHS_WAREHOUSE.customs_name)
                    || key == nameof(WHS_WAREHOUSE.contact_name)
                    || key == nameof(WHS_WAREHOUSE.contact_phone)
                    || key == nameof(WHS_WAREHOUSE.contact_email)
                    || key == nameof(WHS_WAREHOUSE.create_user)
                    || key == nameof(WHS_WAREHOUSE.last_modify_user);

                #region Between 查询

                if (string.Equals(item.op, "between", StringComparison.OrdinalIgnoreCase))
                {
                    if (isCreationTimeField)
                    {
                        if (!string.IsNullOrWhiteSpace(item.start) && DateTime.TryParse(item.start, out var startTime))
                        {
                            query = query.Where(x => x.CreationTime >= startTime.Date);
                        }

                        if (!string.IsNullOrWhiteSpace(item.end) && DateTime.TryParse(item.end, out var endTime))
                        {
                            query = query.Where(x => x.CreationTime < endTime.Date.AddDays(1));
                        }
                    }

                    continue;
                }

                #endregion

                if (string.IsNullOrWhiteSpace(item.val))
                    continue;

                var val = item.val.Trim();

                #region 字符串查询

                if (isStringField)
                {
                    if (string.Equals(item.op, "Contain", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.Where(x => EF.Property<string>(x, key) != null && EF.Property<string>(x, key).Contains(val));
                    }
                    else if (string.Equals(item.op, "Not Contain", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.Where(x => EF.Property<string>(x, key) == null || !EF.Property<string>(x, key).Contains(val));
                    }
                    else if (item.op == "=")
                    {
                        query = query.Where(x => EF.Property<string>(x, key) == val);
                    }

                    continue;
                }

                #endregion

                #region Warehouse Type 查询

                if (isWarehouseTypeField && int.TryParse(val, out var warehouseType))
                {
                    query = item.op switch
                    {
                        "=" => query.Where(x => x.warehouse_type == warehouseType),

                        ">" => query.Where(x => x.warehouse_type > warehouseType),

                        ">=" => query.Where(x => x.warehouse_type >= warehouseType),

                        "<" => query.Where(x => x.warehouse_type < warehouseType),

                        "<=" => query.Where(x => x.warehouse_type <= warehouseType),

                        "!=" => query.Where(x => x.warehouse_type != warehouseType),

                        _ => query
                    };

                    continue;
                }

                #endregion

                #region CreationTime 查询

                if (isCreationTimeField && DateTime.TryParse(val, out var creationTime))
                {
                    query = item.op switch
                    {
                        "=" => query.Where(x => x.CreationTime >= creationTime.Date && x.CreationTime < creationTime.Date.AddDays(1)),

                        ">" => query.Where(x => x.CreationTime > creationTime),

                        ">=" => query.Where(x => x.CreationTime >= creationTime),

                        "<" => query.Where(x => x.CreationTime < creationTime),

                        "<=" => query.Where(x => x.CreationTime < creationTime.Date.AddDays(1)),

                        _ => query
                    };
                }

                #endregion
            }

            query = query.OrderByDescending(x => x.CreationTime);

            var totalCount = await query.CountAsync();

            var warehouseList = await query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var outputList = ObjectMapper.Map<List<WhsWarehouseOutput>>(warehouseList);

            return new PagedResultDto<WhsWarehouseOutput>
            {
                TotalCount = totalCount,
                Items = outputList
            };
        }
        #endregion

        #region 详情

        /// <summary>
        /// 根据 PK 查询 Warehouse 详情
        /// 当前用户只能查询自己部门关联的 Warehouse
        /// </summary>
        public async Task<WhsWarehouseOutput> GetWhsWarehouseByPk(WhsWarehousePkInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Warehouse PK can not be empty.");
            }

            //var userSession = await _sessionManager.UserSession();

            //if (userSession == null ||
            //    string.IsNullOrWhiteSpace(userSession.dept_pk))
            //{
            //    throw new AppException("Current user department can not be empty.");
            //}

            //var deptPk = userSession.dept_pk.Trim();
            var warehousePk = input.pk.Trim();

            var hasRelation = await _warehouseDeptRepository.GetAllReadonly()
                .AnyAsync(x => x.warehouse_pk == warehousePk);//&& x.dept_pk == deptPk

            if (!hasRelation)
            {
                throw new AppException("Warehouse does not exist or you do not have permission.");
            }

            var warehouse = await _warehouseRepository.GetAllReadonly().FirstOrDefaultAsync(x => x.pk == warehousePk);

            if (warehouse == null)
            {
                throw new AppException("Warehouse does not exist.");
            }

            return ObjectMapper.Map<WhsWarehouseOutput>(warehouse);
        }

        #endregion

        #region 增，改
        /// <summary>
        /// Warehouse 新增/修改
        /// pk 为空表示新增，pk 有值表示修改
        /// Warehouse 自动关联当前登录用户的部门
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<WhsWarehouseOutput> SaveWhsWarehouse(WhsWarehouseSaveInput input)
        {
            #region 参数校验

            if (input == null)
            {
                throw new AppException("Input can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(input.warehouse_code))
            {
                throw new AppException("Warehouse code can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(input.warehouse_name))
            {
                throw new AppException("Warehouse name can not be empty.");
            }

            #endregion

            #region 当前登录用户

            //var userSession = await _sessionManager.UserSession();

            //if (userSession == null)
            //{
            //    throw new AppException("Current user session can not be empty.");
            //}

            //if (string.IsNullOrWhiteSpace(userSession.dept_pk))
            //{
            //    throw new AppException("Current user department can not be empty.");
            //}

            //var deptPk = userSession.dept_pk.Trim();
            //var deptPk = "90D05321-1C3A-4FB0-BCF0-D07E7F621E2A";
            var warehouseCode = input.warehouse_code.Trim();
            var warehouseName = input.warehouse_name.Trim();

            #endregion

            #region 新增

            if (string.IsNullOrWhiteSpace(input.pk))
            {
                //校验当前部门下 Warehouse Code 是否重复
                var warehouseCodeExists = await (
                    from warehouseDept in _warehouseDeptRepository.GetAll()
                    join warehouse in _warehouseRepository.GetAll()
                    on warehouseDept.warehouse_pk equals warehouse.pk
                    where
                    //warehouseDept.dept_pk == deptPk
                    //&& 
                    warehouse.warehouse_code == warehouseCode
                    select warehouse.pk
                ).AnyAsync();

                if (warehouseCodeExists)
                {
                    throw new AppException($"Warehouse code [{warehouseCode}] already exists.");
                }

                //DTO 映射为 Warehouse 实体
                var warehouseEntity = ObjectMapper.Map<WHS_WAREHOUSE>(input);
                warehouseEntity.pk = Guid.NewGuid().ToString();
                warehouseEntity.warehouse_code = warehouseCode;
                warehouseEntity.warehouse_name = warehouseName;
                warehouseEntity.short_name = NormalizeWarehouseValue(input.short_name);
                warehouseEntity.country_code = NormalizeWarehouseValue(input.country_code);
                warehouseEntity.province = NormalizeWarehouseValue(input.province);
                warehouseEntity.city = NormalizeWarehouseValue(input.city);
                warehouseEntity.district = NormalizeWarehouseValue(input.district);
                warehouseEntity.detail_address = NormalizeWarehouseValue(input.detail_address);
                warehouseEntity.zip_code = NormalizeWarehouseValue(input.zip_code);
                warehouseEntity.port_code = NormalizeWarehouseValue(input.port_code);
                warehouseEntity.customs_code = NormalizeWarehouseValue(input.customs_code);
                warehouseEntity.customs_name = NormalizeWarehouseValue(input.customs_name);
                warehouseEntity.contact_name = NormalizeWarehouseValue(input.contact_name);
                warehouseEntity.contact_phone = NormalizeWarehouseValue(input.contact_phone);
                warehouseEntity.contact_email = NormalizeWarehouseValue(input.contact_email);

                await _warehouseRepository.InsertAsync(warehouseEntity);

                //新增 Warehouse 和当前部门的关联关系
                var warehouseDeptEntity = new WHS_WAREHOUSE_DEPT
                {
                    pk = Guid.NewGuid().ToString(),
                    warehouse_pk = warehouseEntity.pk,
                    //dept_pk = deptPk
                };
                await _warehouseDeptRepository.InsertAsync(warehouseDeptEntity);
                await CurrentUnitOfWork.SaveChangesAsync();
                var output = ObjectMapper.Map<WhsWarehouseOutput>(warehouseEntity);
                //output.dept_pk = deptPk;
                return output;
            }

            #endregion

            #region 修改

            var warehousePk = input.pk.Trim();

            //校验当前用户部门是否关联该 Warehouse
            var warehouseDeptExists = await _warehouseDeptRepository
                    .GetAll()
                    .AnyAsync(x => x.warehouse_pk == warehousePk);// && x.dept_pk == deptPk

            if (!warehouseDeptExists)
            {
                throw new AppException("Warehouse does not exist or you do not have permission.");
            }

            //查询 Warehouse 实体
            var warehouseEntityForUpdate = await _warehouseRepository.GetAll().FirstOrDefaultAsync(x => x.pk == warehousePk);

            if (warehouseEntityForUpdate == null)
            {
                throw new AppException("Warehouse does not exist.");
            }

            //校验当前部门下 Warehouse Code 是否与其他 Warehouse 重复
            var duplicateWarehouseCode = await (
                from warehouseDept in _warehouseDeptRepository.GetAll()
                join warehouse in _warehouseRepository.GetAll()
                on warehouseDept.warehouse_pk equals warehouse.pk
                where
                //warehouseDept.dept_pk == deptPk
                //&&
                warehouse.pk != warehousePk
                && warehouse.warehouse_code == warehouseCode
                select warehouse.pk
            ).AnyAsync();

            if (duplicateWarehouseCode)
            {
                throw new AppException($"Warehouse code [{warehouseCode}] already exists.");
            }

            //记录不能被前端修改的字段
            var originalId = warehouseEntityForUpdate.Id;
            var originalPk = warehouseEntityForUpdate.pk;
            var originalCreationTime = warehouseEntityForUpdate.CreationTime;
            var originalCreatorUserId = warehouseEntityForUpdate.CreatorUserId;
            var originalCreateUser = warehouseEntityForUpdate.create_user;

            //把 DTO 映射到数据库已查询出来的实体。
            //修改时不能重新 Map 一个 WHS_WAREHOUSE，
            //必须映射到当前 EF Core 已跟踪的实体。
            ObjectMapper.Map(input, warehouseEntityForUpdate);

            //恢复不允许修改的字段
            warehouseEntityForUpdate.Id = originalId;
            warehouseEntityForUpdate.pk = originalPk;

            //统一处理字符串前后空格
            warehouseEntityForUpdate.warehouse_code = warehouseCode;
            warehouseEntityForUpdate.warehouse_name = warehouseName;
            warehouseEntityForUpdate.short_name = NormalizeWarehouseValue(input.short_name);
            warehouseEntityForUpdate.country_code = NormalizeWarehouseValue(input.country_code);
            warehouseEntityForUpdate.province = NormalizeWarehouseValue(input.province);
            warehouseEntityForUpdate.city = NormalizeWarehouseValue(input.city);
            warehouseEntityForUpdate.district = NormalizeWarehouseValue(input.district);
            warehouseEntityForUpdate.detail_address = NormalizeWarehouseValue(input.detail_address);
            warehouseEntityForUpdate.zip_code = NormalizeWarehouseValue(input.zip_code);
            warehouseEntityForUpdate.port_code = NormalizeWarehouseValue(input.port_code);
            warehouseEntityForUpdate.customs_code = NormalizeWarehouseValue(input.customs_code);
            warehouseEntityForUpdate.customs_name = NormalizeWarehouseValue(input.customs_name);
            warehouseEntityForUpdate.contact_name = NormalizeWarehouseValue(input.contact_name);
            warehouseEntityForUpdate.contact_phone = NormalizeWarehouseValue(input.contact_phone);
            warehouseEntityForUpdate.contact_email = NormalizeWarehouseValue(input.contact_email);

            await _warehouseRepository.UpdateAsync(warehouseEntityForUpdate);

            await CurrentUnitOfWork.SaveChangesAsync();

            var updateOutput = ObjectMapper.Map<WhsWarehouseOutput>(warehouseEntityForUpdate);

            //updateOutput.dept_pk = deptPk;

            return updateOutput;

            #endregion
        }

        /// <summary>
        /// 清理 Warehouse 字符串字段
        /// 空字符串转 null，非空字符串去除首尾空格
        /// </summary>
        private static string NormalizeWarehouseValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除 Warehouse
        /// 如果还关联其他部门，只解除当前部门关系；
        /// 如果没有其他部门关联，同时删除 Warehouse 主表。
        /// </summary>
        public async Task DeleteWhsWarehouse(WhsWarehousePkInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Warehouse PK can not be empty.");
            }

            //var userSession = await _sessionManager.UserSession();

            //if (userSession == null ||
            //    string.IsNullOrWhiteSpace(userSession.dept_pk))
            //{
            //    throw new AppException("Current user department can not be empty.");
            //}

            //var deptPk = userSession.dept_pk.Trim();
            var warehousePk = input.pk.Trim();

            var warehouseDept = await _warehouseDeptRepository.GetAll().FirstOrDefaultAsync(x => x.warehouse_pk == warehousePk);//&& x.dept_pk == deptPk

            if (warehouseDept == null)
            {
                throw new AppException("Warehouse does not exist or you do not have permission.");
            }

            var warehouse = await _warehouseRepository.GetAll().FirstOrDefaultAsync(x => x.pk == warehousePk);

            if (warehouse == null)
            {
                await _warehouseDeptRepository.DeleteAsync(warehouseDept);
                await CurrentUnitOfWork.SaveChangesAsync();
                return;
            }

            var relationCount = await _warehouseDeptRepository.GetAll().CountAsync(x => x.warehouse_pk == warehousePk);

            //先删除当前部门关系
            await _warehouseDeptRepository.DeleteAsync(warehouseDept);

            //只有当前一个部门关联时，才删除 Warehouse 主表。
            if (relationCount <= 1)
            {
                await _warehouseRepository.DeleteAsync(warehouse);
            }
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        #endregion

        #region 下拉
        /// <summary>
        /// Warehouse 下拉列表
        /// 只返回当前登录用户部门关联的 Warehouse。
        ///
        /// 支持过滤字段：
        /// 1. warehouse_code
        /// 2. warehouse_name
        /// 3. short_name
        ///
        /// 支持操作符：
        /// 1. Contain
        /// 2. Not Contain
        /// 3. =
        /// </summary>
        public async Task<List<WhsWarehouseSelectOutput>> QueryWhsWarehouseSelect(WhsWarehouseSelectQueryInput input)
        {
            input ??= new WhsWarehouseSelectQueryInput();
            input.filters ??= new List<QueryFilterDto>();

            #region 当前登录用户

            //var userSession = await _sessionManager.UserSession();

            //if (userSession == null || string.IsNullOrWhiteSpace(userSession.dept_pk))
            //{
            //    throw new AppException("Current user department can not be empty.");
            //}

            //var deptPk = userSession.dept_pk.Trim();
            //var deptPk = "74F87CAF-7044-40D1-A6E1-9E64B32264D1";
            #endregion


            var warehousePkQuery = _warehouseDeptRepository
                .GetAllReadonly()
                .Where(x => x.dept_pk != null && x.warehouse_pk != null)//&& x.dept_pk == deptPk
                .Select(x => x.warehouse_pk);

            var query = _warehouseRepository
                .GetAllReadonly()
                .Where(x => x.pk != null && warehousePkQuery.Contains(x.pk));

            #region 查询条件

            foreach (var filter in input.filters)
            {
                if (filter == null || string.IsNullOrWhiteSpace(filter.key) || string.IsNullOrWhiteSpace(filter.val))
                {
                    continue;
                }

                var key = filter.key.Trim();
                var val = filter.val.Trim();
                var op = filter.op?.Trim();

                var isSupportedField = key == nameof(WHS_WAREHOUSE.warehouse_code)
                    || key == nameof(WHS_WAREHOUSE.warehouse_name)
                    || key == nameof(WHS_WAREHOUSE.short_name);

                // 下拉接口只允许查询这三个字段，
                // 避免前端传入任意字段。
                if (!isSupportedField)
                {
                    continue;
                }

                if (string.Equals(op, "Contain", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => EF.Property<string>(x, key) != null && EF.Property<string>(x, key).Contains(val));

                    continue;
                }

                if (string.Equals(op, "Not Contain", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => EF.Property<string>(x, key) == null || !EF.Property<string>(x, key).Contains(val));

                    continue;
                }

                if (string.Equals(op, "=", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => EF.Property<string>(x, key) == val);
                }
            }

            #endregion

            #region 限制返回数量

            var maxResultCount = input.MaxResultCount;

            if (maxResultCount <= 0)
            {
                maxResultCount = 50;
            }

            if (maxResultCount > 200)
            {
                maxResultCount = 200;
            }

            #endregion

            #region 查询并返回

            var warehouseList = await query
                .OrderBy(x => x.warehouse_code)
                .ThenBy(x => x.warehouse_name)
                .Take(maxResultCount)
                .Select(x => new WhsWarehouseSelectOutput
                {
                    pk = x.pk,
                    warehouse_code = x.warehouse_code,
                    warehouse_name = x.warehouse_name,
                    short_name = x.short_name,
                    label = (x.warehouse_code ?? string.Empty)
                        + " - "
                        + (!string.IsNullOrWhiteSpace(x.short_name) ? x.short_name : x.warehouse_name)
                })
                .ToListAsync();

            return warehouseList;

            #endregion
        }
        #endregion
    }
}
