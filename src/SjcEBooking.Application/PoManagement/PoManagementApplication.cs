// using System.Collections.Generic;
// using Abp.AutoMapper;
// using System.Linq;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PoManagement.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using Microsoft.EntityFrameworkCore;

// namespace SjcEBooking.Application.PoManagement
// {
//     /// <summary>
//     /// Po管理业务实现
//     /// </summary>
//     public class PoManagementApplication : SjcEBookingApplicationBase, IPoManagementApplication
//     {
//         private readonly IRepositoryService _repositoryService;

//         public PoManagementApplication(IRepositoryService repositoryService)
//         {
//             _repositoryService = repositoryService;
//         }

//         /// <summary>
//         /// 根据订单号获取PO主表详情
//         /// </summary>
//         /// <param name="number">订单号</param>
//         /// <returns>PO主表详情</returns>
//         public async Task<PoHeadDtoOutput> GetByPoNumber(string number)
//         {
//             var normalizedNumber = NormalizeInput(number);

//             if (string.IsNullOrWhiteSpace(normalizedNumber))
//             {
//                 throw new AppException(L("PoNumberCannotBeEmpty"));
//             }

//             var poHead = (await _repositoryService.PoHeadRepository.GetAllListAsync())
//                 .FirstOrDefault(x => x.po_number == normalizedNumber);

//             if (poHead == null)
//             {
//                 throw new AppException(L("PoNotFound", normalizedNumber));
//             }

//             return ObjectMapper.Map<PoHeadDtoOutput>(poHead);
//         }


//         /// <summary>
//         /// 分页查询商品行
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         public async Task<PagedResultDto<PoLineDtoOutput>> PagePoLine(PoLinePageQueryInput input)
//         {
//             // 根据主表的pk 查询子表的分页信息
//             var query = _repositoryService.PoLineRepository.GetAll()
//                 .Where(x => x.po_head_pk == input.po_head_pk && x.is_active == 1);

//             var totalCount = await query.CountAsync();

//             // 应用排序
//             var items = query
//                 .OrderBy(x => x.line_number)
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToList();

//             var dtoItems = ObjectMapper.Map<List<PoLineDtoOutput>>(items);

//             return new PagedResultDto<PoLineDtoOutput>(totalCount, dtoItems);
//         }

//         /// <summary>
//         /// 查询商品行详情（包含子行列表）
//         /// </summary>
//         /// <param name="poLinePk">商品行主键</param>
//         /// <returns>商品行详情（含子行）</returns>
//         public async Task<PoLineDetailOutput> GetPoLineDetail(string poLinePk)
//         {
//             var normalizedPk = NormalizeInput(poLinePk);

//             if (string.IsNullOrWhiteSpace(normalizedPk))
//             {
//                 throw new AppException(L("PoLinePkCannotBeEmpty"));
//             }

//             var poLine = (await _repositoryService.PoLineRepository.GetAllListAsync())
//                 .FirstOrDefault(x => x.pk == normalizedPk && x.is_active == 1);

//             if (poLine == null)
//             {
//                 throw new AppException(L("PoLineNotFound", normalizedPk));
//             }

//             var poLineDto = ObjectMapper.Map<PoLineDtoOutput>(poLine);

//             // 获取子行列表
//             var subLines = (await _repositoryService.PoSubLineRepository.GetAllListAsync())
//                 .Where(x => x.po_line_pk == normalizedPk)
//                 .OrderBy(x => x.seq_number)
//                 .ToList();

//             return new PoLineDetailOutput
//             {
//                 po_line = poLineDto,
//                 po_sub_lines = ObjectMapper.Map<List<PoSubLineDtoOutput>>(subLines)
//             };
//         }

//         /// <summary>
//         /// 搜索PO列表（分页）
//         /// </summary>
//         /// <param name="input">查询条件</param>
//         /// <returns>PO列表分页结果</returns>
//         public async Task<PagedResultDto<PoHeadDtoOutput>> SearchPoList(PoSearchInput input)
//         {
//             var query = _repositoryService.PoHeadRepository.GetAll()
//                 .Where(x => x.is_active == 1);

//             // 应用搜索条件
//             if (!string.IsNullOrWhiteSpace(input.po_number))
//             {
//                 query = query.Where(x => x.po_number.Contains(input.po_number));
//             }

//             if (!string.IsNullOrWhiteSpace(input.buyer_name))
//             {
//                 query = query.Where(x => x.buyer_name.Contains(input.buyer_name));
//             }

//             if (!string.IsNullOrWhiteSpace(input.seller_name))
//             {
//                 query = query.Where(x => x.seller_name.Contains(input.seller_name));
//             }

//             if (!string.IsNullOrWhiteSpace(input.order_status))
//             {
//                 query = query.Where(x => x.status == input.order_status);
//             }

//             if (!string.IsNullOrWhiteSpace(input.origin))
//             {
//                 query = query.Where(x => x.origin_name.Contains(input.origin) || x.origin_code.Contains(input.origin));
//             }

//             if (!string.IsNullOrWhiteSpace(input.destination))
//             {
//                 query = query.Where(x => x.destination_name.Contains(input.destination) || x.destination_code.Contains(input.destination));
//             }

//             // 日期范围过滤
//             if (!string.IsNullOrWhiteSpace(input.order_date_from))
//             {
//                 query = query.Where(x => x.po_date.CompareTo(input.order_date_from) >= 0);
//             }

//             if (!string.IsNullOrWhiteSpace(input.order_date_to))
//             {
//                 query = query.Where(x => x.po_date.CompareTo(input.order_date_to) <= 0);
//             }

//             var totalCount = await query.CountAsync();

//             // 应用分页和排序
//             var items = query
//                 .OrderByDescending(x => x.po_date)
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToList();

//             var dtoItems = ObjectMapper.Map<List<PoHeadDtoOutput>>(items);

//             return new PagedResultDto<PoHeadDtoOutput>(totalCount, dtoItems);
//         }

//         /// <summary>
//         /// 根据ID获取PO详情（包括明细行）
//         /// </summary>
//         /// <param name="id">PO主表ID</param>
//         /// <returns>PO详情</returns>
//         public async Task<PoDetailOutput> GetPoDetail(string id)
//         {
//             var normalizedId = NormalizeInput(id);

//             if (string.IsNullOrWhiteSpace(normalizedId))
//             {
//                 throw new AppException(L("PoNumberCannotBeEmpty"));
//             }

//             var poHead = (await _repositoryService.PoHeadRepository.GetAllListAsync())
//                 .FirstOrDefault(x => x.po_number == normalizedId && x.is_active == 1);

//             if (poHead == null)
//             {
//                 throw new AppException(L("PoNotFound", normalizedId));
//             }

//             var poHeadDto = ObjectMapper.Map<PoHeadDtoOutput>(poHead);

//             // 获取PO明细行 
//             var poLines = (await _repositoryService.PoLineRepository.GetAllListAsync())
//                 .Where(x => x.po_head_pk == poHead.pk && x.is_active == 1)
//                 .OrderBy(x => x.line_number);

//             return new PoDetailOutput
//             {
//                 po_head = poHeadDto,
//                 po_lines = ObjectMapper.Map<List<PoLineDtoOutput>>(poLines)
//             };
//         }

//         /// <summary>
//         /// 保存PO（新增或更新）
//         /// </summary>
//         /// <param name="input">PO数据</param>
//         /// <returns>保存结果</returns>
//         public async Task<PoSaveOutput> SavePo(PoSaveInput input)
//         {
//             if (input?.po_head == null)
//             {
//                 throw new AppException(L("InvalidPoData"));
//             }

//             PO_HEAD poHead;

//             if (input.po_head.id > 0)
//             {
//                 // 更新
//                 poHead = await _repositoryService.PoHeadRepository.GetAsync(input.po_head.id);
//                 if (poHead == null)
//                 {
//                     throw new AppException(L("PoNotFound", input.po_head.id));
//                 }

//                 // 更新主表字段
//                 poHead.po_number = input.po_head.po_number;
//                 poHead.po_date = input.po_head.order_date;
//                 poHead.status = input.po_head.order_status;
//                 poHead.buyer_name = input.po_head.buyer_name;
//                 poHead.buyer_address1 = input.po_head.buyer_address; // 合并到address1
//                 poHead.seller_name = input.po_head.seller_name;
//                 poHead.seller_address1 = input.po_head.seller_address; // 合并到address1
//                 poHead.booking_confirm_date = input.po_head.booking_conf_date;
//                 poHead.origin_name = input.po_head.origin;
//                 poHead.destination_name = input.po_head.destination;
//                 poHead.ex_required_date = input.po_head.ex_required_date;
//                 poHead.instore_date = input.po_head.in_store_date;
//                 poHead.incoterm = input.po_head.incoterm;
//                 poHead.service_level = input.po_head.service_level;
//                 poHead.transport_mode = input.po_head.transport_mode;
//                 poHead.container_mode = input.po_head.container_mode;
//                 poHead.currency = input.po_head.currency;

//                 await _repositoryService.PoHeadRepository.UpdateAsync(poHead);
//             }
//             else
//             {
//                 // 新增
//                 poHead = new PO_HEAD
//                 {
//                     pk = System.Guid.NewGuid().ToString(),
//                     is_active = 1,
//                     po_number = input.po_head.po_number,
//                     po_date = input.po_head.order_date,
//                     status = input.po_head.order_status ?? "Draft",
//                     buyer_name = input.po_head.buyer_name,
//                     buyer_address1 = input.po_head.buyer_address,
//                     seller_name = input.po_head.seller_name,
//                     seller_address1 = input.po_head.seller_address,
//                     booking_confirm_date = input.po_head.booking_conf_date,
//                     origin_name = input.po_head.origin,
//                     destination_name = input.po_head.destination,
//                     ex_required_date = input.po_head.ex_required_date,
//                     instore_date = input.po_head.in_store_date,
//                     incoterm = input.po_head.incoterm,
//                     service_level = input.po_head.service_level,
//                     transport_mode = input.po_head.transport_mode,
//                     container_mode = input.po_head.container_mode,
//                     currency = input.po_head.currency,
//                 };

//                 poHead = await _repositoryService.PoHeadRepository.InsertAsync(poHead);
//             }

//             // 保存PO明细行
//             if (input.po_lines != null && input.po_lines.Count > 0)
//             {
//                 // 删除旧明细行
//                 var oldLines = (await _repositoryService.PoLineRepository.GetAllListAsync())
//                     .Where(x => x.po_head_pk == poHead.pk);
//                 foreach (var oldLine in oldLines)
//                 {
//                     await _repositoryService.PoLineRepository.DeleteAsync(oldLine);
//                 }

//                 // 新增明细行
//                 foreach (var lineData in input.po_lines)
//                 {
//                     var poLine = new PO_LINE
//                     {
//                         pk = System.Guid.NewGuid().ToString(),
//                         po_head_pk = poHead.pk,
//                         is_active = 1,
//                         line_number = lineData.line_no,
//                         product_code = lineData.part_no,
//                         line_reference = lineData.line_reference,
//                         product_desc = lineData.product_description,
//                         ordered_qty = lineData.quantity,
//                         expected_qty = lineData.qty_invoiced,
//                         booked_qty = lineData.qty_booked,
//                         packed_qty = lineData.qty_received,
//                         qty_unit = lineData.unit_of_qty,
//                         item_price = lineData.item_price,
//                         line_price = lineData.line_price,
//                         weight = lineData.actual_weight,
//                         weight_unit = lineData.unit_of_weight,
//                         volume = lineData.actual_volume,
//                         volume_unit = lineData.unit_of_volume,
//                         width = (decimal?)lineData.width,
//                         height = (decimal?)lineData.height,
//                         length = (decimal?)lineData.length,
//                         inner_pack = lineData.total_inner_packs,
//                         required_instore_date = lineData.req_in_store,
//                         line_status = lineData.line_status ?? "Open",
//                         sub_line_no = lineData.sub_line_no,
//                         additional_info = lineData.additional_information,
//                         special_instruction = lineData.special_instructions,
//                         additional_terms = lineData.additional_terms,
//                         incoterm = lineData.incoterm,
//                         confirm_no = lineData.confirm_no,
//                         required_exworks_date = lineData.req_ex_works,
//                         ship_start_date = lineData.ship_window_start,
//                         ship_end_date = lineData.ship_window_end,
//                         hs_code = lineData.hs_code,
//                         is_priority_line = lineData.line_is_priority ? 1 : 0,
//                     };

//                     await _repositoryService.PoLineRepository.InsertAsync(poLine);
//                 }
//             }

//             return new PoSaveOutput
//             {
//                 id = poHead.Id,
//                 po_number = poHead.po_number
//             };
//         }

//         /// <summary>
//         /// 删除PO
//         /// </summary>
//         /// <param name="id">PO主表ID</param>
//         /// <returns>删除结果</returns>
//         public async Task DeletePo(long id)
//         {
//             var poHead = await _repositoryService.PoHeadRepository.GetAsync(id);

//             if (poHead == null)
//             {
//                 throw new AppException(L("PoNotFound", id));
//             }

//             // 软删除PO主表
//             poHead.is_active = 0;
//             await _repositoryService.PoHeadRepository.UpdateAsync(poHead);

//             // 软删除相关明细行
//             var poLines = (await _repositoryService.PoLineRepository.GetAllListAsync())
//                 .Where(x => x.po_head_pk == poHead.pk);

//             foreach (var line in poLines)
//             {
//                 line.is_active = 0;
//                 await _repositoryService.PoLineRepository.UpdateAsync(line);
//             }
//         }

//         /// <summary>
//         /// 上传PO文件
//         /// </summary>
//         /// <param name="input">上传文件数据</param>
//         /// <returns>上传结果</returns>
//         public async Task<PoUploadOutput> UploadPo(PoUploadInput input)
//         {
//             // 此方法为占位符，实现取决于业务需求
//             // 可以解析Excel/CSV文件并批量插入PO数据
//             await Task.CompletedTask;
//             return new PoUploadOutput
//             {
//                 success_count = 0,
//                 fail_count = 0,
//                 po_numbers = new List<string>()
//             };
//         }
//     }
// }