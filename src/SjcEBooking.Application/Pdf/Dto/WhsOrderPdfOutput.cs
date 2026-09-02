using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Dto
{
    public class WhsOrderPdfOutput
    {
        public string logoBase64 { get; set; }
        public EBOOKING_WHS_ORDER whsOrder { get; set; }

        public string vesselVoyage { get; set; }
        public string portOfLoadingDesc { get; set; }
        public string portOfDischargeDesc { get; set; }
        public string portOfDeliveryDesc { get; set; }

        //发件人
        public ADD_JOB_ADDRESS shipper { get; set; }
        //收件人
        public ADD_JOB_ADDRESS consignee { get; set; }
        public ADD_JOB_ADDRESS others { get; set; }
        // 子表
        public List<WHS_ORDER_ITEM>itemList { get; set; }
        public string plantId { get; set; }
        /// <summary>
        /// 当前登录用户所属公司，用于打印公司抬头。
        /// </summary>
        public SYS_COMPANY company { get; set; }

        /// <summary>
        /// 当前 WHS Order 关联的 Warehouse。
        /// </summary>
        public WHS_WAREHOUSE warehouse { get; set; }

        public int container20Gp { get; set; }

        public int container40Gp { get; set; }

        public int container40Hq { get; set; }

        public int container45Hq { get; set; }

        public bool isLcl { get; set; }

        public bool hasDangerousGoods { get; set; }

        public bool hasBattery { get; set; }

        public decimal totalPieces { get; set; }

        public decimal totalCartons { get; set; }

        public decimal totalGrossWeight { get; set; }

        public decimal totalNetWeight { get; set; }

        public decimal totalVolume { get; set; }
    }
}
