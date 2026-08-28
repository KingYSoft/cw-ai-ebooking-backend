using Sjc.Application.WhsOrder.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    #region 导入入参
    public class WhsOrderImportJsonInput
    {
        public List<WhsOrderSaveInput> orders { get; set; } = new List<WhsOrderSaveInput>();
    }

    public class WhsOrderImportJsonOutput
    {
        public int totalCount { get; set; }
        public int successCount { get; set; }
        public int failedCount { get; set; }

        public List<WhsOrderImportJsonRowOutput> results { get; set; } = new List<WhsOrderImportJsonRowOutput>();
    }

    public class WhsOrderImportJsonRowOutput
    {
        public int rowNumber { get; set; }

        /// <summary>
        /// Carrier SO Number
        /// </summary>
        public string wso_so_number { get; set; }

        /// <summary>
        /// 系统自动生成的 SO Number
        /// </summary>
        public string wso_consign_no { get; set; }

        public string pk { get; set; }

        public bool success { get; set; }

        public string reason { get; set; }
    }
    #endregion

}
