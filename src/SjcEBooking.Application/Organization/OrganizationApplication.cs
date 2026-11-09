using SjcEBooking.Application.Organization.Dto;
using SjcEBooking.Application.Organization.Job;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using Abp.BackgroundJobs;
using Abp.Application.Services.Dto;
using Facade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.DomainService.Share.App;
using Dapper;
using Abp.Runtime.Caching;
using SjcEBooking.Application.Organization.Cache;
using Abp.Json;
using Abp.Extensions;
using Abp.Collections.Extensions;
using System.Linq.Dynamic.Core;
using SjcEBooking.DomainService.Authorization.Session;

namespace SjcEBooking.Application.Organization
{
    /// <summary>
    /// Organization 应用服务实现
    /// </summary>
    public class OrganizationApplication : SjcEBookingApplicationBase, IOrganizationApplication
    {
        private readonly IOrgHeaderRepository _orgHeaderRepository;
        private readonly IOrgDetailRepository _orgDetailRepository;
        private readonly IOrgContactRepository _orgContactRepository;
        private readonly IOrgAddressRepository _orgAddressRepository;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ICacheManager _cacheManager;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ISessionManager _sessionManager;

        public OrganizationApplication(
            IOrgHeaderRepository orgHeaderRepository,
            IOrgDetailRepository orgDetailRepository,
            IOrgContactRepository orgContactRepository,
            IOrgAddressRepository orgAddressRepository,
            IAppSqlServerRepository appSqlServerRepository,
            ICacheManager cacheManager,
            IBackgroundJobManager backgroundJobManager,
            ISessionManager sessionManager)
        {
            _orgHeaderRepository = orgHeaderRepository;
            _orgDetailRepository = orgDetailRepository;
            _orgContactRepository = orgContactRepository;
            _orgAddressRepository = orgAddressRepository;
            _appSqlServerRepository = appSqlServerRepository;
            _cacheManager = cacheManager;
            _backgroundJobManager = backgroundJobManager;
            _sessionManager = sessionManager;
        }

        /// <summary>
        /// 分页查询 Organization 列表
        /// </summary>
        public async Task<PagedResultDto<OrgListDtoOutput>> QueryPage(OrgQueryInput input)
        {
            input ??= new OrgQueryInput();

            var query = _orgHeaderRepository.GetAll()
                .ApplyFilters(input.filters, new HashSet<string>
                {
                    "id", "pk", "org_code", "org_full_name", "org_is_active",
                    "org_is_consignee", "org_is_consignor",
                    "org_is_transport_client", "org_is_warehouse_client",
                    "org_is_forwarder", "org_is_shipping_provider",
                    "org_is_broker", "org_is_shipping_line",
                    "org_category", "org_screening_status"
                });

            var totalCount = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(input.Sorting) &&
                input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
            {
                query = query.OrderByDescending(x => x.Id);
            }
            else
            {
                query = query.OrderBy(x => x.Id);
            }

            var items = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();

            var pkList = items.Select(x => x.pk).ToList();

            var allAddresses = new List<ORG_ADDRESS>();
            var allDetails = new List<ORG_DETAIL>();
            var allContacts = new List<ORG_CONTACT>();
            if (pkList.Count > 0)
            {
                using (var multi = await _appSqlServerRepository.QueryMultipleAsync(@"

select t.*
from org_address t
where t.is_active = 1
    and t.org_header
in @pks;

select t.*
from org_detail t
where t.is_active = 1
    and t.org_header
in @pks;

select t.*
from org_contact t
where t.is_active = 1
    and t.org_header
in @pks;
", new { pks = pkList.ToArray() }))
                {
                    var _list1 = await multi.ReadAsync<ORG_ADDRESS>();
                    var _list2 = await multi.ReadAsync<ORG_DETAIL>();
                    var _list3 = await multi.ReadAsync<ORG_CONTACT>();

                    allAddresses = _list1.AsList();
                    allDetails = _list2.AsList();
                    allContacts = _list3.AsList();
                }
            }
            // // 一次性批量获取所有子表数据
            // var allAddresses = await _orgAddressRepository.GetAll()
            //     .Where(x => pkList.Contains(x.org_header) && x.is_active == 1)
            //     .ToListAsync();

            // var allDetails = await _orgDetailRepository.GetAll()
            //     .Where(x => pkList.Contains(x.org_header) && x.is_active == 1)
            //     .ToListAsync();

            // var allContacts = await _orgContactRepository.GetAll()
            //     .Where(x => pkList.Contains(x.org_header) && x.is_active == 1)
            //     .ToListAsync();

            // 按 pk 分组
            var addressGroup = allAddresses.GroupBy(x => x.org_header).ToDictionary(g => g.Key, g => g.ToList());
            var detailGroup = allDetails.GroupBy(x => x.org_header).ToDictionary(g => g.Key, g => g.FirstOrDefault());
            var contactGroup = allContacts.GroupBy(x => x.org_header).ToDictionary(g => g.Key, g => g.ToList());

            var dtos = new List<OrgListDtoOutput>();

            foreach (var item in items)
            {
                var dto = ObjectMapper.Map<OrgListDtoOutput>(item);

                // 获取地址信息（优先获取 OFC 类型的地址）
                var addresses = addressGroup.GetValueOrDefault(item.pk) ?? new List<ORG_ADDRESS>();
                var ofcAddress = addresses.FirstOrDefault(x => x.address_type == "OFC");

                if (ofcAddress != null)
                {
                    dto.ofc_address = ObjectMapper.Map<OrgAddressDtoOutput>(ofcAddress);
                }

                // 获取详细信息
                var detail = detailGroup.GetValueOrDefault(item.pk);
                dto.detail = ObjectMapper.Map<OrgDetailDtoOutput>(detail);

                // 获取联系人列表
                var contacts = contactGroup.GetValueOrDefault(item.pk) ?? new List<ORG_CONTACT>();
                dto.contacts = contacts.Select(x => ObjectMapper.Map<OrgContactDtoOutput>(x)).ToList();

                // 获取地址列表
                dto.addresses = addresses.Where(a => a.address_type != "OFC")
                    .Select(x => ObjectMapper.Map<OrgAddressDtoOutput>(x)).ToList();

                dtos.Add(dto);
            }

            return new PagedResultDto<OrgListDtoOutput>
            {
                TotalCount = totalCount,
                Items = dtos
            };
        }

        /// <summary>
        /// 根据主键获取 Organization 详情（含子表）
        /// </summary>
        public async Task<OrgQueryDetailOutput> GetById(long id)
        {
            // 1 查询主表
            var entity = await _orgHeaderRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new AppException(L("RecordNotFound"));

            var output = ObjectMapper.Map<OrgQueryDetailOutput>(entity);

            // 2 查询 Detail（一对一）
            var detail = await _orgDetailRepository.FirstOrDefaultAsync(x =>
                x.org_header == entity.pk && x.is_active == 1);
            output.detail = ObjectMapper.Map<OrgDetailDtoOutput>(detail);

            // 3 查询 Contact（一对多）
            var contacts = await _orgContactRepository
                .GetAllListAsync(x => x.org_header == entity.pk && x.is_active == 1);
            output.contacts = contacts.Select(x => ObjectMapper.Map<OrgContactDtoOutput>(x)).ToList();

            // 4 查询 Address（一对多）
            var addresses = await _orgAddressRepository
                .GetAllListAsync(x => x.org_header == entity.pk && x.is_active == 1);
            output.addresses = addresses.Where(a => a.address_type != "OFC")
                .Select(x => ObjectMapper.Map<OrgAddressDtoOutput>(x)).ToList();

            var ofc = addresses.FirstOrDefault(a => a.address_type == "OFC");
            if (ofc != null)
            {
                output.ofc_address = ObjectMapper.Map<OrgAddressDtoOutput>(ofc);
            }
            return output;
        }

        /// <summary>
        /// 创建或更新 Organization（主表 + 子表一起提交）
        /// pk 为空时创建，pk 不为空时更新
        /// </summary>
        public async Task<OrgCreateOrUpdateOutput> CreateOrUpdate(OrgCreateOrUpdateInput input)
        {
            input.addresses ??= new List<OrgAddressCreateUpdateDtoInput>();
            input.ofc_address ??= new OrgAddressCreateUpdateDtoInput();
            if (string.IsNullOrWhiteSpace(input.org_full_name))
            {
                throw new AppException("Company Full Name can not null");
            }
            if (string.IsNullOrWhiteSpace(input.org_code))
            {
                throw new AppException("Company Full Name can not null");
            }

            if (!string.IsNullOrWhiteSpace(input.ofc_address.address1)
                || !string.IsNullOrWhiteSpace(input.ofc_address.address2)
                || !string.IsNullOrWhiteSpace(input.ofc_address.address3)
                || !string.IsNullOrWhiteSpace(input.ofc_address.phone)
                || !string.IsNullOrWhiteSpace(input.ofc_address.fax)
                || !string.IsNullOrWhiteSpace(input.ofc_address.city)
                || !string.IsNullOrWhiteSpace(input.ofc_address.postal_code)
                || !string.IsNullOrWhiteSpace(input.ofc_address.email)
                || !string.IsNullOrWhiteSpace(input.ofc_address.state)
                || !string.IsNullOrWhiteSpace(input.ofc_address.country_code)
                || !string.IsNullOrWhiteSpace(input.ofc_address.port_code))
            {
                input.ofc_address.company_name = input.org_full_name;
                input.ofc_address.code = input.org_code;
                input.ofc_address.short_code = input.org_code;
                input.ofc_address.address_type = "OFC";
                input.addresses.Add(input.ofc_address);
            }
            ORG_HEADER entity;

            if (string.IsNullOrWhiteSpace(input.pk))
            {
                // ========== 创建 ==========
                entity = ObjectMapper.Map<ORG_HEADER>(input);
                entity.pk = Guid.NewGuid().ToString();
                entity.org_is_active = 1;
                entity.Id = await _orgHeaderRepository.InsertAndGetIdAsync(entity);
            }
            else
            {
                // ========== 更新 ==========
                entity = await _orgHeaderRepository.FirstOrDefaultAsync(x => x.pk == input.pk);
                if (entity == null)
                    throw new AppException(L("RecordNotFound"));
                input.create_user = entity.create_user;

                ObjectMapper.Map(input, entity);
                await _orgHeaderRepository.UpdateAsync(entity);
            }

            // ========== Detail（一对一：先删后插） ==========
            await _orgDetailRepository.DeleteAsync(x => x.org_header == entity.pk);
            if (input.detail != null)
            {
                var detail = ObjectMapper.Map<ORG_DETAIL>(input.detail);
                detail.pk = Guid.NewGuid().ToString();
                detail.org_header = entity.pk;
                detail.is_active = 1;
                detail.Id = await _orgDetailRepository.InsertAndGetIdAsync(detail);
            }

            // ========== Contact（一对多：先删后插） ==========
            await _orgContactRepository.DeleteAsync(x => x.org_header == entity.pk);
            if (input.contacts != null && input.contacts.Any())
            {
                foreach (var contactInput in input.contacts)
                {
                    var contact = ObjectMapper.Map<ORG_CONTACT>(contactInput);
                    contact.pk = Guid.NewGuid().ToString();
                    contact.org_header = entity.pk;
                    contact.is_active = 1;
                    contact.Id = await _orgContactRepository.InsertAndGetIdAsync(contact);
                }
            }

            // ========== Address（一对多：先删后插） ==========
            await _orgAddressRepository.DeleteAsync(x => x.org_header == entity.pk);
            if (input.addresses != null && input.addresses.Any())
            {
                foreach (var addressInput in input.addresses)
                {
                    var address = ObjectMapper.Map<ORG_ADDRESS>(addressInput);
                    address.pk = Guid.NewGuid().ToString();
                    address.org_header = entity.pk;
                    address.is_active = 1;
                    address.Id = await _orgAddressRepository.InsertAndGetIdAsync(address);
                }
            }

            return new OrgCreateOrUpdateOutput()
            {
                Id = entity.Id,
                pk = entity.pk,
                org_code = entity.org_code,
            };
        }

        /// <summary>
        /// 删除 Organization（软删除，同时清理子表）
        /// </summary>
        public async Task Delete(long id)
        {
            var entity = await _orgHeaderRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new AppException(L("RecordNotFound"));

            using (var unitOfWork = UnitOfWorkManager.Begin())
            {
                // 删除子表
                await _orgDetailRepository.DeleteAsync(x => x.org_header == entity.pk);
                await _orgContactRepository.DeleteAsync(x => x.org_header == entity.pk);
                await _orgAddressRepository.DeleteAsync(x => x.org_header == entity.pk);

                // 删除主表
                await _orgHeaderRepository.DeleteAsync(x => x.Id == id);

                await unitOfWork.CompleteAsync();
            }
        }
        public async Task<OrganizationSaveOrgAddressOutput> SaveOrgAddress(OrganizationSaveOrgAddressInput input)
        {
            input ??= new OrganizationSaveOrgAddressInput();

            var normalizedAddressType = NormalizeInput(input.address_type)?.ToUpperInvariant();
            if (normalizedAddressType != "SHIPPER"
                && normalizedAddressType != "CONSIGNEE"
                && normalizedAddressType != "PICKUP"
                && normalizedAddressType != "DELIVERY"
                && normalizedAddressType != "AGENT"
                && normalizedAddressType != "NOTIFY_PARTY"
                && normalizedAddressType != "NOTIFY_PARTY2"
                && normalizedAddressType != "LOCAL_AGENT"
                && normalizedAddressType != "OVERSEAS_AGENT")
            {
                throw new AppException("address type incorrect.");
            }
            var sequence = await _appSqlServerRepository.ExecuteScalarAsync<long>("SELECT NEXT VALUE FOR seq_s");
            var code = $"TMP{sequence:D8}";
            var orgHeaderEntity = ObjectMapper.Map<ORG_HEADER>(new OrgHeaderCreateUpdateDtoInput
            {
                pk = Guid.NewGuid().ToString(),
                org_code = code,
                org_full_name = NormalizeInput(input.company_name),
                org_is_active = 1,
                org_is_consignor = normalizedAddressType == "SHIPPER" ? 1 : 0,
                org_is_consignee = normalizedAddressType == "CONSIGNEE" ? 1 : 0,
                org_is_forwarder = normalizedAddressType == "LOCAL_AGENT"
                    || normalizedAddressType == "OVERSEAS_AGENT" ? 1 : 0,
                org_is_temp_account = 1
            });
            var orgHeaderPk = orgHeaderEntity.pk;
            orgHeaderEntity.Id = await _orgHeaderRepository.InsertAndGetIdAsync(orgHeaderEntity);
            var orgAddressEntity1 = ObjectMapper.Map<ORG_ADDRESS>(new OrgAddressCreateUpdateDtoInput
            {
                is_active = 1,
                code = code,
                company_name = NormalizeInput(input.company_name),
                address_type = "OFC",
                address1 = NormalizeInput(input.address1),
                address2 = NormalizeInput(input.address2),
                address3 = NormalizeInput(input.address3),
                city = NormalizeInput(input.city),
                state = NormalizeInput(input.state),
                postal_code = NormalizeInput(input.postal_code),
                country_code = NormalizeInput(input.country_code),
                phone = NormalizeInput(input.phone),
                fax = NormalizeInput(input.fax),
                mobile = NormalizeInput(input.mobile),
                email = NormalizeInput(input.email),
                port_code = NormalizeInput(input.port_code),
                org_header = orgHeaderPk.ToString()
            });
            orgAddressEntity1.Id = await _orgAddressRepository.InsertAndGetIdAsync(orgAddressEntity1);

            ORG_CONTACT orgContactEntity = null;
            if (!string.IsNullOrWhiteSpace(input.contact))
            {
                orgContactEntity = ObjectMapper.Map<ORG_CONTACT>(new OrgContactCreateUpdateDtoInput
                {
                    is_active = 1,
                    contact_name = NormalizeInput(input.contact),
                    phone = NormalizeInput(input.phone),
                    mobile = NormalizeInput(input.mobile),
                    email = NormalizeInput(input.email),
                    org_header = orgHeaderPk.ToString()
                });
                orgContactEntity.Id = await _orgContactRepository.InsertAndGetIdAsync(orgContactEntity);
            }

            var addr = ObjectMapper.Map<OrgAddressDtoOutput>(orgAddressEntity1);
            if (orgContactEntity != null)
            {
                addr.contacts = [ObjectMapper.Map<OrgContactDtoOutput>(orgContactEntity)];
            }
            var output = new OrganizationSaveOrgAddressOutput
            {
                address = addr
            };

            // if (orgHeaderEntity.org_is_temp_account == 1)
            // {
            //     await _backgroundJobManager.EnqueueAsync<SendTempOrgAddressEmailJob, SendTempOrgAddressEmailJobArgs>(new SendTempOrgAddressEmailJobArgs
            //     {
            //         org_pk = orgHeaderPk,
            //         org_code = code,
            //         company_name = NormalizeInput(input.company_name),
            //         address_type = normalizedAddressType,
            //         address1 = NormalizeInput(input.address1),
            //         address2 = NormalizeInput(input.address2),
            //         address3 = NormalizeInput(input.address3),
            //         city = NormalizeInput(input.city),
            //         state = NormalizeInput(input.state),
            //         postal_code = NormalizeInput(input.postal_code),
            //         country_code = NormalizeInput(input.country_code),
            //         contact = NormalizeInput(input.contact),
            //         phone = NormalizeInput(input.phone),
            //         fax = NormalizeInput(input.fax),
            //         mobile = NormalizeInput(input.mobile),
            //         email = NormalizeInput(input.email),
            //         port_code = NormalizeInput(input.port_code)
            //     });
            // }

            return output;
        }
        public async Task<OrganizationQueryOrgAddressOutput> QueryOrgAddress(OrganizationQueryOrgAddressInput input)
        {
            input ??= new OrganizationQueryOrgAddressInput();
            var userSession = await _sessionManager.UserSession();
            var skipCount = Math.Max(input.SkipCount, 0);
            var maxResultCount = input.MaxResultCount <= 0
                ? 10
                : Math.Min(input.MaxResultCount, 100);
            var cache = _cacheManager.GetOrganizationQueryOrgAddressCache();
            var cacheKey = input.ToJsonString().ToMd5();
            var output = await cache.GetAsync(cacheKey, async () =>
            {
                var dp = new Dapper.DynamicParameters();
                dp.Add("skipCount", skipCount);
                dp.Add("maxResultCount", maxResultCount);
                var whereIf = string.Empty;
                var ownerOrgHeaderPk = string.Empty;
                if (!string.IsNullOrWhiteSpace(input.query))
                {
                    whereIf += " AND (t.org_code LIKE @query OR t.org_full_name LIKE @query) ";
                    dp.Add("query", $"{input.query.Trim()}%");
                }
                if (input.address_type == "SHIPPER")
                {
                    whereIf += " AND t.org_is_consignor = 1 ";
                    ownerOrgHeaderPk = userSession.org_header_pk;
                    var d = userSession.shipper_org_header_pk_list?
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct()
                        .ToList() ?? new List<string>();
                    if (!string.IsNullOrWhiteSpace(ownerOrgHeaderPk) && !d.Contains(ownerOrgHeaderPk))
                    {
                        d.Add(ownerOrgHeaderPk);
                    }
                    whereIf += " AND t.pk in @ccc_org_header_pk ";
                    dp.Add("ccc_org_header_pk", d);
                    dp.Add("ownerOrgHeaderPk", ownerOrgHeaderPk);
                }
                else if (input.address_type == "CONSIGNEE")
                {
                    whereIf += " AND t.org_is_consignee = 1 ";
                    var d = userSession.consignee_org_header_pk_list;
                    if (d == null || d.Count <= 0)
                    {
                        d = new List<string>();
                    }
                    whereIf += " AND t.pk in @ccc_org_header_pk ";
                    dp.Add("ccc_org_header_pk", d);
                }
                else if (input.address_type == "DELIVERY")
                {
                    // ALL
                }
                else if (input.address_type == "PICKUP")
                {
                    // ALL
                }
                else if (input.address_type == "AGENT")
                {
                    // ALL
                    var d = userSession.agent_org_header_pk_list;
                    if (d == null || d.Count <= 0)
                    {
                        d = new List<string>();
                    }
                    whereIf += " AND t.pk in @ccc_org_header_pk ";
                    dp.Add("ccc_org_header_pk", d);
                }
                else if (input.address_type == "LOCAL_AGENT")
                {
                    whereIf += " AND t.org_is_forwarder = 1 ";
                }
                else if (input.address_type == "OVERSEAS_AGENT")
                {
                    whereIf += " AND t.org_is_forwarder = 1 ";
                }
                else if (input.address_type == "DEBTOR")
                {
                    whereIf += " AND EXISTS(SELECT 1 FROM org_detail d where d.org_header = t.pk and d.is_active = 1 AND d.is_debtor = 1) ";
                }
                else if (input.address_type == "CREDITOR")
                {
                    whereIf += " AND EXISTS(SELECT 1 FROM org_detail d where d.org_header = t.pk and d.is_active = 1 AND d.is_creditor = 1) ";
                }
                else
                {
                    // ALL
                }

                var sql = @$"
SELECT
    t.org_full_name,
    t.org_code,
    r.code AS address_code,
    r.*
FROM org_header t
    INNER JOIN org_address r on r.org_header = t.pk and r.is_active = 1
WHERE 1 = 1
    AND t.org_is_active = 1
    AND r.address_type = 'OFC'
    {whereIf}
";
                var orderBy = "ORDER BY t.org_code ASC";
                if (input.address_type == "SHIPPER" && !string.IsNullOrWhiteSpace(ownerOrgHeaderPk))
                {
                    orderBy = "ORDER BY (CASE WHEN t.pk = @ownerOrgHeaderPk THEN 1 ELSE 0 END) DESC, t.org_code ASC";
                }
                if (!string.IsNullOrWhiteSpace(input.query))
                {
                    orderBy = input.address_type == "SHIPPER" && !string.IsNullOrWhiteSpace(ownerOrgHeaderPk)
                        ? @"ORDER BY (CASE WHEN t.pk = @ownerOrgHeaderPk THEN 1 ELSE 0 END) DESC, (CASE WHEN t.org_code = @queryCode THEN 1 ELSE 0 END) DESC, t.org_code ASC"
                        : @"ORDER BY (CASE WHEN t.org_code = @queryCode THEN 1 ELSE 0 END) DESC, t.org_code ASC";
                    dp.Add("queryCode", input.query);
                }
                var totalSql = @$"
SELECT COUNT(1)
FROM org_header t
    INNER JOIN org_address r on r.org_header = t.pk and r.is_active = 1
WHERE 1 = 1
    AND t.org_is_active = 1
    AND r.address_type = 'OFC'
    {whereIf}
";
                var pageSql = @$"
{sql}
{orderBy}
OFFSET @skipCount ROWS FETCH NEXT @maxResultCount ROWS ONLY
";
                var total = 0;
                var list = new List<OrganizationQueryOrgAddressDto>();
                using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
{totalSql};
{pageSql}             
", dp))
                {
                    var _total = await multi.ReadFirstAsync<int>();
                    var _list = await multi.ReadAsync<OrganizationQueryOrgAddressDto>();

                    total = _total;
                    list = _list.AsList();
                }
                var headerPks = list.Where(x => !string.IsNullOrWhiteSpace(x.org_header))
                    .Select(x => x.org_header)
                    .Distinct()
                    .ToArray();
                var contacts = new List<OrgContactDtoOutput>();
                if (headerPks.Length > 0)
                {
                    using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
SELECT c.*
FROM org_contact c
WHERE 1=1
    AND c.is_active = 1
    AND c.org_header IN @headerPks;
", new { headerPks }))
                    {
                        var _list1 = await multi.ReadAsync<OrgContactDtoOutput>();

                        contacts = _list1.AsList();
                    }
                }

                var contactGroup = contacts
                    .GroupBy(x => x.org_header)
                    .ToDictionary(g => g.Key, g => g.ToList());
                foreach (var ll in list)
                {
                    if (!string.IsNullOrWhiteSpace(ll.org_header)
                        && contactGroup.TryGetValue(ll.org_header, out var orgContacts))
                    {
                        ll.contacts = orgContacts;
                    }
                }

                return new OrganizationQueryOrgAddressOutput()
                {
                    Items = list,
                    TotalCount = total
                };
            });
            if (output.Items.Count == 0)
            {
                cache.Remove(cacheKey);
            }
            return output;
        }

        /// <summary>
        /// 获取Carrier下拉数据
        /// inputStr：前端下拉输入，模糊查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<OrganizationQueryCarrierOutput> QueryCarrier(OrganizationQueryCarrierInput input)
        {
            input ??= new OrganizationQueryCarrierInput();
            var cache = _cacheManager.GetQueryCarrierCache();
            var cacheKey = input.ToJsonString().ToMd5();
            var output = await cache.GetAsync(cacheKey, async () =>
            {
                var result = new OrganizationQueryCarrierOutput();
                var dp = new Dapper.DynamicParameters();
                var whereIf = string.Empty;

                var orderBy = "ORDER BY t.org_code ASC";
                // 构造模糊查询条件
                if (!string.IsNullOrWhiteSpace(input.inputStr))
                {
                    whereIf += " AND (t.org_code LIKE @queryLike OR t.org_full_name LIKE @queryLike) ";
                    dp.Add("queryLike", $"{input.inputStr.Trim()}%");
                    orderBy = @"ORDER BY (CASE WHEN t.org_code = @queryCode THEN 1 ELSE 0 END) DESC";
                    dp.Add("queryCode", input.inputStr);
                }

                var query = $@"
SELECT DISTINCT
  a.org_code,
  a.org_full_name
FROM
  (
    SELECT
      TOP 100 t.org_code,
       t.org_full_name
    FROM
      org_header t
    WHERE
      1 = 1
      AND t.org_is_active = 1  
      AND t.org_is_shipping_line = 1  
      {whereIf}
    {orderBy}
  ) a
";
                var list = await _appSqlServerRepository.QueryAsync<OrganizationQueryCarrierOutputDto>(query, dp);
                result.list = list.AsList();
                return result;
            });

            if (output.list.Count == 0)
            {
                cache.Remove(cacheKey);
            }
            return output;
        }
    }
}
