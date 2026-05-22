using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Baiwang.Dto
{
    public class BatchRedVatInvoiceInput
    {
        public List<RedVatInvoiceInput> Items { get; set; }
    }
    public class RedVatInvoiceInput
    {
        /// <summary>
        /// TTH pk，推荐前端传这个
        /// </summary>
        public string TthPk { get; set; }

        /// <summary>
        /// Job Invoice No，例如 tth_number:S260000002WG/D
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// 红冲订单号，可不传，不传默认用原 invoice no + R
        /// </summary>
        public string RedOrderNo { get; set; }
    }

    public class BatchRedVatInvoiceOutput
    {
        public string TthPk { get; set; }

        public string InvoiceNo { get; set; }

        public bool Success { get; set; }

        public string ErrorMessage { get; set; }

        public string RedConfirmSerialNo { get; set; }

        public string RedInfoSerialNo { get; set; }

        public string SerialNo { get; set; }

        public BaiwangOutputInvoiceFastRedOutput Result { get; set; }
    }
}
