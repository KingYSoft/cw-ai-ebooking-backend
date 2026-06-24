// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.PoManagement.Dto;

// /// <summary>
// /// PO明细行详情输出（包含明细行和子行列表）
// /// </summary>
// public class PoLineDetailOutput
// {
//     /// <summary>
//     /// PO明细行信息
//     /// </summary>
//     public PoLineDtoOutput po_line { get; set; }

//     /// <summary>
//     /// PO子行列表
//     /// </summary>
//     public List<PoSubLineDtoOutput> po_sub_lines { get; set; } = new();
// }

// /// <summary>
// /// PO详情输出（包含主表和明细行）
// /// </summary>
// public class PoDetailOutput
// {
//     /// <summary>
//     /// PO主表信息
//     /// </summary>
//     public PoHeadDtoOutput po_head { get; set; }

//     /// <summary>
//     /// PO明细行列表
//     /// </summary>
//     public List<PoLineDtoOutput> po_lines { get; set; } = new();
// }

// /// <summary>
// /// PO保存输入
// /// </summary>
// public class PoSaveInput
// {
//     /// <summary>
//     /// PO主表信息
//     /// </summary>
//     public PoHeadSaveDto po_head { get; set; }

//     /// <summary>
//     /// PO明细行列表
//     /// </summary>
//     public List<PoLineSaveDto> po_lines { get; set; } = new();
// }

// /// <summary>
// /// PO主表保存数据
// /// </summary>
// public class PoHeadSaveDto
// {
//     /// <summary>
//     /// ID（编辑时使用）
//     /// </summary>
//     public long id { get; set; }

//     /// <summary>
//     /// PO号
//     /// </summary>
//     public string po_number { get; set; }

//     /// <summary>
//     /// 买家名称
//     /// </summary>
//     public string buyer_name { get; set; }

//     /// <summary>
//     /// 买家地址
//     /// </summary>
//     public string buyer_address { get; set; }

//     /// <summary>
//     /// 卖家名称
//     /// </summary>
//     public string seller_name { get; set; }

//     /// <summary>
//     /// 卖家地址
//     /// </summary>
//     public string seller_address { get; set; }

//     /// <summary>
//     /// 订单日期
//     /// </summary>
//     public string order_date { get; set; }

//     /// <summary>
//     /// 订单状态
//     /// </summary>
//     public string order_status { get; set; }

//     /// <summary>
//     /// 订舱确认日期
//     /// </summary>
//     public string booking_conf_date { get; set; }

//     /// <summary>
//     /// 订舱确认号
//     /// </summary>
//     public string booking_conf_no { get; set; }

//     /// <summary>
//     /// 起运地
//     /// </summary>
//     public string origin { get; set; }

//     /// <summary>
//     /// 目的地
//     /// </summary>
//     public string destination { get; set; }

//     /// <summary>
//     /// 发票号
//     /// </summary>
//     public string invoice_number { get; set; }

//     /// <summary>
//     /// 发票日期
//     /// </summary>
//     public string invoice_date { get; set; }

//     /// <summary>
//     /// 运输方式
//     /// </summary>
//     public string transport_mode { get; set; }

//     /// <summary>
//     /// 柜型
//     /// </summary>
//     public string container_mode { get; set; }

//     /// <summary>
//     /// 预期交货日期
//     /// </summary>
//     public string ex_required_date { get; set; }

//     /// <summary>
//     /// 入仓日期
//     /// </summary>
//     public string in_store_date { get; set; }

//     /// <summary>
//     /// 原产地
//     /// </summary>
//     public string country_of_origin { get; set; }

//     /// <summary>
//     /// 贸易条款
//     /// </summary>
//     public string incoterm { get; set; }

//     /// <summary>
//     /// 货币
//     /// </summary>
//     public string currency { get; set; }

//     /// <summary>
//     /// 服务级别
//     /// </summary>
//     public string service_level { get; set; }

//     /// <summary>
//     /// 提货点名称
//     /// </summary>
//     public string pickup_name { get; set; }

//     /// <summary>
//     /// 提货点地址
//     /// </summary>
//     public string pickup_address { get; set; }

//     /// <summary>
//     /// 交货点名称
//     /// </summary>
//     public string delivery_name { get; set; }

//     /// <summary>
//     /// 交货点地址
//     /// </summary>
//     public string delivery_address { get; set; }

//     /// <summary>
//     /// 船次号
//     /// </summary>
//     public string shipment_number { get; set; }

//     /// <summary>
//     /// HBL/HAWB
//     /// </summary>
//     public string hbl_hawb { get; set; }

//     /// <summary>
//     /// MBL/MAWB
//     /// </summary>
//     public string mbl_mawb { get; set; }

//     /// <summary>
//     /// 预计启运日期
//     /// </summary>
//     public string etd { get; set; }

//     /// <summary>
//     /// 预计到达日期
//     /// </summary>
//     public string eta { get; set; }

//     /// <summary>
//     /// 船舶名称
//     /// </summary>
//     public string vessel_name { get; set; }

//     /// <summary>
//     /// 航次名称
//     /// </summary>
//     public string voyage_name { get; set; }

//     /// <summary>
//     /// 总金额
//     /// </summary>
//     public decimal total_amount { get; set; }
// }

// /// <summary>
// /// PO明细行保存数据
// /// </summary>
// public class PoLineSaveDto
// {
//     /// <summary>
//     /// 行号
//     /// </summary>
//     public int line_no { get; set; }

//     /// <summary>
//     /// 物料号
//     /// </summary>
//     public string part_no { get; set; }

//     /// <summary>
//     /// 行参考
//     /// </summary>
//     public string line_reference { get; set; }

//     /// <summary>
//     /// 产品描述
//     /// </summary>
//     public string product_description { get; set; }

//     /// <summary>
//     /// 订购数量
//     /// </summary>
//     public decimal quantity { get; set; }

//     /// <summary>
//     /// 发票数量
//     /// </summary>
//     public decimal qty_invoiced { get; set; }

//     /// <summary>
//     /// 收货数量
//     /// </summary>
//     public decimal qty_received { get; set; }

//     /// <summary>
//     /// 剩余数量
//     /// </summary>
//     public decimal qty_remaining { get; set; }

//     /// <summary>
//     /// 数量单位
//     /// </summary>
//     public string unit_of_qty { get; set; }

//     /// <summary>
//     /// 单价
//     /// </summary>
//     public decimal item_price { get; set; }

//     /// <summary>
//     /// 行金额
//     /// </summary>
//     public decimal line_price { get; set; }

//     /// <summary>
//     /// 订舱数量
//     /// </summary>
//     public decimal qty_booked { get; set; }

//     /// <summary>
//     /// 未交数量
//     /// </summary>
//     public decimal qty_open { get; set; }

//     /// <summary>
//     /// 颜色
//     /// </summary>
//     public string colour { get; set; }

//     /// <summary>
//     /// 尺码
//     /// </summary>
//     public string size { get; set; }

//     /// <summary>
//     /// 内层包装数
//     /// </summary>
//     public int total_inner_packs { get; set; }

//     /// <summary>
//     /// 要求入仓日期
//     /// </summary>
//     public string req_in_store { get; set; }

//     /// <summary>
//     /// 行状态
//     /// </summary>
//     public string line_status { get; set; }

//     /// <summary>
//     /// 子行号
//     /// </summary>
//     public string sub_line_no { get; set; }

//     /// <summary>
//     /// 实际体积
//     /// </summary>
//     public decimal actual_volume { get; set; }

//     /// <summary>
//     /// 体积单位
//     /// </summary>
//     public string unit_of_volume { get; set; }

//     /// <summary>
//     /// 实际重量
//     /// </summary>
//     public decimal actual_weight { get; set; }

//     /// <summary>
//     /// 重量单位
//     /// </summary>
//     public string unit_of_weight { get; set; }

//     /// <summary>
//     /// 附加信息
//     /// </summary>
//     public string additional_information { get; set; }

//     /// <summary>
//     /// 特殊说明
//     /// </summary>
//     public string special_instructions { get; set; }

//     /// <summary>
//     /// 附加条款
//     /// </summary>
//     public string additional_terms { get; set; }

//     /// <summary>
//     /// 贸易条款
//     /// </summary>
//     public string incoterm { get; set; }

//     /// <summary>
//     /// 确认号
//     /// </summary>
//     public string confirm_no { get; set; }

//     /// <summary>
//     /// 确认日期
//     /// </summary>
//     public string confirm_date { get; set; }

//     /// <summary>
//     /// 要求出厂日期
//     /// </summary>
//     public string req_ex_works { get; set; }

//     /// <summary>
//     /// 船期窗口开始
//     /// </summary>
//     public string ship_window_start { get; set; }

//     /// <summary>
//     /// 船期窗口结束
//     /// </summary>
//     public string ship_window_end { get; set; }

//     /// <summary>
//     /// 宽度
//     /// </summary>
//     public decimal width { get; set; }

//     /// <summary>
//     /// 高度
//     /// </summary>
//     public decimal height { get; set; }

//     /// <summary>
//     /// 长度
//     /// </summary>
//     public decimal length { get; set; }

//     /// <summary>
//     /// 提货点
//     /// </summary>
//     public string pickup { get; set; }

//     /// <summary>
//     /// 提货点地址
//     /// </summary>
//     public string pickup_address { get; set; }

//     /// <summary>
//     /// 交货点
//     /// </summary>
//     public string delivery { get; set; }

//     /// <summary>
//     /// 交货点地址
//     /// </summary>
//     public string delivery_address { get; set; }

//     /// <summary>
//     /// HS编码
//     /// </summary>
//     public string hs_code { get; set; }

//     /// <summary>
//     /// 是否优先
//     /// </summary>
//     public bool line_is_priority { get; set; }

//     /// <summary>
//     /// 危险品物质
//     /// </summary>
//     public string dg_substance { get; set; }

//     /// <summary>
//     /// 危险品等级
//     /// </summary>
//     public string dg_class { get; set; }

//     /// <summary>
//     /// 危险品联系人
//     /// </summary>
//     public string dg_contact { get; set; }
// }

// /// <summary>
// /// PO保存输出
// /// </summary>
// public class PoSaveOutput
// {
//     /// <summary>
//     /// PO主表ID
//     /// </summary>
//     public long id { get; set; }

//     /// <summary>
//     /// PO号
//     /// </summary>
//     public string po_number { get; set; }
// }

// /// <summary>
// /// PO上传输入
// /// </summary>
// public class PoUploadInput
// {
//     /// <summary>
//     /// 文件数据（前端处理FormData）
//     /// </summary>
//     public byte[] file_data { get; set; }

//     /// <summary>
//     /// 文件名
//     /// </summary>
//     public string file_name { get; set; }
// }

// /// <summary>
// /// PO上传输出
// /// </summary>
// public class PoUploadOutput
// {
//     /// <summary>
//     /// 成功导入条数
//     /// </summary>
//     public int success_count { get; set; }

//     /// <summary>
//     /// 失败条数
//     /// </summary>
//     public int fail_count { get; set; }

//     /// <summary>
//     /// 导入的PO号列表
//     /// </summary>
//     public List<string> po_numbers { get; set; } = new();
// }
