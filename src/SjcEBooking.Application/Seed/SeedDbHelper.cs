using Abp.Authorization;
using Abp.Extensions;
using Facade.Dapper.SqlServer;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Seed
{
    public class SeedDbHelper : Abp.Dependency.ITransientDependency
    {
        private readonly IFacadeConfiguration _facadeConfiguration;
        private readonly IAppSqlServerRepository _appSqlServerRepository;

        public SeedDbHelper(IAppSqlServerRepository appSqlServerRepository,
            IFacadeConfiguration facadeConfiguration)
        {
            //_context = context;
            _appSqlServerRepository = appSqlServerRepository;
            _facadeConfiguration = facadeConfiguration;
        }

        public async Task Create()
        {
            await CreateAdmin();
        }

        private async Task CreateAdmin()
        {
            //             var adminRole = await _appRepository.QueryFirstOrDefaultAsync<T_ROLE>(@"
            // SELECT  t.*
            //   FROM [t_role] t where t.role_name ='admin'
            // ");
            //             var roleId = 0L;
            //             if (adminRole == null)
            //             {
            //                 roleId = await _roleRepository.InsertAndGetIdAsync(new T_ROLE
            //                 {
            //                     role_name = "admin",
            //                     is_static = 1,
            //                     color = "red",
            //                     desc = "administrator"
            //                 });
            //             }
            //             else
            //             {
            //                 roleId = adminRole.Id;
            //                 if (adminRole.IsDeleted)
            //                 {
            //                     adminRole.IsDeleted = false;
            //                     adminRole.is_static = 1;
            //                     await _roleRepository.UpdateAsync(adminRole);
            //                 }
            //             }

            //             // Grant all permissions to admin role for host

            //             var grantedPermissions = (await _rolePermissionRepository.GetAllAsync(a => a.role_id == roleId))
            //                 .Select(p => p.permission_name)
            //                 .ToList();

            //             var permissions = PermissionFinder
            //                 .GetAllPermissions(new MyAuthorizationProvider())
            //                 .Where(p => !grantedPermissions.Contains(p.Name))
            //                 .ToList();

            //             if (permissions.Any())
            //             {
            //                 foreach (var p in permissions)
            //                 {
            //                     await _rolePermissionRepository.InsertAsync(new T_ROLE_PERMISSION
            //                     {
            //                         permission_name = p.Name,
            //                         role_id = roleId
            //                     });
            //                 }
            //             }
            //             // 组织
            //             var org = await _appRepository.QueryFirstOrDefaultAsync<T_ORGANIZATION>(@"
            // SELECT
            // 	t.* 
            // FROM
            // 	t_organization t 
            // WHERE
            // 	t.IsDeleted = 0 
            // 	AND t.group_type = 'SELF' 
            //     AND t.org_type = 'COMPANY'
            // 	AND t.parent_id IS NULL 
            // ORDER BY
            // 	t.Id ASC
            // ");
            //             var orgId = 0L;
            //             if (org == null)
            //             {
            //                 orgId = await _organizationRepository.InsertAndGetIdAsync(new T_ORGANIZATION
            //                 {
            //                     code = "00001",
            //                     name = "Caesar",
            //                     group_type = "SELF",
            //                     org_type = "COMPANY",
            //                     is_disable = 0,
            //                     parent_id = null,
            //                     short_name = "caesar",
            //                     cn_name = "",
            //                 });
            //             }
            //             else
            //             {
            //                 orgId = org.Id;
            //             }

            //             // admin user
            //             var adminUser = await _appRepository.QueryFirstOrDefaultAsync<T_USER>(@"
            // select t.*
            //   from [t_user] t
            //  where t.email_address = 'admin'
            // ");
            //             var userId = 0L;
            //             if (adminUser == null)
            //             {
            //                 userId = await _userRepository.InsertAndGetIdAsync(new T_USER
            //                 {
            //                     name = "admin",
            //                     email_address = "admin",
            //                     password = "123456",
            //                     organization_id = orgId,
            //                     phone_number = "",
            //                     is_disable = 0,
            //                     is_admin = 1,
            //                 });
            //             }
            //             else
            //             {
            //                 userId = adminUser.Id;
            //                 if (adminUser.IsDeleted)
            //                 {
            //                     adminUser.IsDeleted = false;
            //                     await _userRepository.UpdateAsync(adminUser);
            //                 }
            //             }

            //             await _appRepository.ExecuteAsync(@"
            // delete from [t_user_role] where [user_id] = @user_id and [role_id] = @role_id
            // ", new { user_id = userId, role_id = roleId });

            //             // Assign Admin role to admin user
            //             await _appRepository.ExecuteAsync(@"
            // insert into  t_user_role ([user_id], [role_id])
            // values(@user_id, @role_id)
            // ", new { user_id = userId, role_id = roleId });

            await Task.CompletedTask;
        }


        /// <summary>
        /// Excel导入，全球港口信息
        /// </summary>
        /// <returns></returns>
        public async Task ExcelImportPortInfo()
        {
            if (!string.IsNullOrWhiteSpace(_facadeConfiguration.ProtCodeExcelPath))
            {
                var excelPath = _facadeConfiguration.ProtCodeExcelPath;
                if (System.IO.File.Exists(excelPath))
                {
                    using (var stream = System.IO.File.OpenRead(excelPath))
                    {
                        using (var package = new OfficeOpenXml.ExcelPackage(stream))
                        {
                            var dt = new System.Data.DataTable("RL_PORT_CODE");
                            dt.Columns.Add("pk", typeof(string));
                            dt.Columns.Add("rl_code", typeof(string));
                            dt.Columns.Add("rl_is_active", typeof(string));
                            dt.Columns.Add("rl_port_name", typeof(string));
                            dt.Columns.Add("rl_iata", typeof(string));
                            dt.Columns.Add("rl_has_airport", typeof(string));
                            dt.Columns.Add("rl_has_seaport", typeof(string));
                            dt.Columns.Add("rl_has_rail", typeof(string));
                            dt.Columns.Add("rl_has_terminal", typeof(string));
                            dt.Columns.Add("rl_country_code", typeof(string));

                            OfficeOpenXml.ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                            // 获取数据行数
                            int RowNum = worksheet.Dimension.Rows;
                            // 获取每行数据，从第一行开始 
                            for (int row = 2; row <= RowNum; row++)
                            {
                                var pk = worksheet.Cells[row, 1].GetValue<string>();
                                var rl_code = worksheet.Cells[row, 2].GetValue<string>();
                                if (string.IsNullOrWhiteSpace(pk))
                                {
                                    continue;
                                }
                                pk = pk.Trim();
                                if (string.IsNullOrWhiteSpace(rl_code))
                                {
                                    continue;
                                }
                                rl_code = rl_code.Trim();
                                // if (c_code.Length != 2)
                                // {
                                //     continue;
                                // }
                                // var un_code = $"{c_code}{p_code}";
                                //var p = await _portInfoRepository.FirstOrDefaultAsync(a => a.un_code == un_code);
                                //if (p != null)
                                //{
                                //    //p.country_name = worksheet.Cells[row, 2].GetValue<string>();
                                //    //await _portInfoRepository.UpdateAsync(p);
                                //    continue;
                                //}

                                //var d = new T_PORT_INFO()
                                //{
                                //    un_code = un_code,
                                //    country_code = c_code,
                                //    country_name = worksheet.Cells[row, 2].GetValue<string>(),
                                //    port_code = p_code,
                                //    port_name = worksheet.Cells[row, 4].GetValue<string>(),
                                //    name_wo_diacritics = worksheet.Cells[row, 5].GetValue<string>(),
                                //    sub_division = worksheet.Cells[row, 6].GetValue<string>(),
                                //    status = worksheet.Cells[row, 7].GetValue<string>(),
                                //    date = worksheet.Cells[row, 8].GetValue<string>(),
                                //    iata = worksheet.Cells[row, 9].GetValue<string>(),
                                //    coordinates = worksheet.Cells[row, 10].GetValue<string>(),
                                //    remarks = worksheet.Cells[row, 11].GetValue<string>()
                                //};
                                //await _portInfoRepository.InsertAndGetIdAsync(d);

                                //                                 var count = await _appSqlServerRepository.QueryFirstOrDefaultAsync<int>(@"
                                // select count(1) from rl_port_code where rl_code = @rl_code
                                // ", new { rl_code });
                                var count = 0;
                                if (count <= 0)
                                {
                                    if (dt.Rows.Count == 4500)
                                    {
                                        await _appSqlServerRepository.SqlBulkInsert(dt, "RL_PORT_CODE");
                                        dt.Rows.Clear();
                                    }
                                    var newRow = dt.NewRow();
                                    newRow["pk"] = pk;
                                    newRow["rl_code"] = rl_code;
                                    var is_active = worksheet.Cells[row, 3].GetValue<string>();
                                    newRow["rl_is_active"] = is_active.IsNullOrWhiteSpace() ? "0" : is_active.Trim();

                                    var port_name = worksheet.Cells[row, 4].GetValue<string>();
                                    newRow["rl_port_name"] = port_name.IsNullOrWhiteSpace() ? null : port_name.Trim();

                                    var iata = worksheet.Cells[row, 5].GetValue<string>();
                                    newRow["rl_iata"] = iata.IsNullOrWhiteSpace() ? null : iata.Trim();

                                    var has_airport = worksheet.Cells[row, 6].GetValue<string>();
                                    newRow["rl_has_airport"] = has_airport.IsNullOrWhiteSpace() ? "0" : has_airport.Trim();

                                    var has_seaport = worksheet.Cells[row, 7].GetValue<string>();
                                    newRow["rl_has_seaport"] = has_seaport.IsNullOrWhiteSpace() ? "0" : has_seaport.Trim();

                                    var has_rail = worksheet.Cells[row, 8].GetValue<string>();
                                    newRow["rl_has_rail"] = has_rail.IsNullOrWhiteSpace() ? "0" : has_rail.Trim();

                                    var has_terminal = worksheet.Cells[row, 9].GetValue<string>();
                                    newRow["rl_has_terminal"] = has_terminal.IsNullOrWhiteSpace() ? "0" : has_terminal.Trim();

                                    var country_code = worksheet.Cells[row, 10].GetValue<string>();
                                    newRow["rl_country_code"] = country_code.IsNullOrWhiteSpace() ? null : country_code.Trim();
                                    dt.Rows.Add(newRow);
                                }
                            }
                            if (dt.Rows.Count > 0)
                            {
                                await _appSqlServerRepository.SqlBulkInsert(dt, "RL_PORT_CODE");
                                dt.Rows.Clear();
                            }
                        }
                    }
                }
            }
        }
    }
}
