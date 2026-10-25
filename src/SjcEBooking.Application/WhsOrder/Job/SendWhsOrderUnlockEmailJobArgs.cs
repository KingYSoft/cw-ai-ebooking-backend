using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder.Job
{

    /// <summary>
    /// Shipping Order Request Unlock 邮件任务参数
    /// </summary>
    public class SendWhsOrderUnlockEmailJobArgs
    {
        /// <summary>
        /// EBooking WHS Order PK
        /// </summary>
        public string order_pk { get; set; }

        /// <summary>
        /// 申请人 User ID
        /// </summary>
        public long? user_id { get; set; }

        /// <summary>
        /// 申请解锁时间
        /// </summary>
        public DateTime request_time { get; set; }

        /// <summary>
        /// 本次请求唯一标识
        /// </summary>
        public string request_id { get; set; }
    }

}
