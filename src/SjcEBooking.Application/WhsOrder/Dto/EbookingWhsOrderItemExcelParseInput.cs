using Microsoft.AspNetCore.Http;
using Sjc.Application.WhsOrder.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    [Serializable]
    public class EbookingWhsOrderItemExcelParseInput
    {
        public string ebooking_whs_order_pk { get; set; }
        public string whs_market_pk { get; set; }
        public string whs_market { get; set; }
    }

    [Serializable]
    public class EbookingWhsOrderItemExcelParseOutput
    {
        public string ebooking_whs_order_pk { get; set; }
        public string whs_market_pk { get; set; }
        public string whs_market { get; set; }
        public bool is_edit { get; set; }
        public int item_count { get; set; }
        public long total_pieces { get; set; }
        public long total_cartons { get; set; }
        public decimal total_gross_weight { get; set; }
        public decimal? total_net_weight { get; set; }
        public decimal total_volume { get; set; }
        public List<WhsOrderItemCreateUpdateInput> item_list { get; set; }
            = new List<WhsOrderItemCreateUpdateInput>();
    }


    public class EbookingWhsOrderItemExcelUploadForm
    {
        public IFormFile file { get; set; }
        public string ebooking_whs_order_pk { get; set; }
        public string whs_market_pk { get; set; }
        public string whs_market { get; set; }
    }
}
