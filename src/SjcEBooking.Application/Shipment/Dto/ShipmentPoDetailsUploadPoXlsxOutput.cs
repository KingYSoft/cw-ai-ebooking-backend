using System;
using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentPoDetailsUploadPoXlsxOutput
    {
        public List<ShipmentPoDetailsUploadPoXlsxOutputDto> list { get; set; } = new List<ShipmentPoDetailsUploadPoXlsxOutputDto>();
    }

    public class ShipmentPoDetailsUploadPoXlsxOutputDto
    {
        /// <summary>
        /// GUID PK
        /// </summary>
        public string pk { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shipment_pk { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string po_number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string item_no { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ref_no { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string desc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? qty { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? package { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string packtype { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal? weight { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal? cbm { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string po_head_pk { get; set; }

    }
}
