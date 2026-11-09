using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Edoc.Dto
{
    /// <summary>
    /// 仓储订单电子文档保存参数。
    /// </summary>
    public class WhsEdocSaveInput
    {
        /// <summary>
        /// 文档类型。
        /// </summary>
        public string file_type { get; set; }

        /// <summary>
        /// 仓储订单 SO 编号，对应 whs_order.wso_consign_no。
        /// </summary>
        public string ref_no { get; set; }
    }
}
