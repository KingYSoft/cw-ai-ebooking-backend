using System;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Net.Mail;
using Facade;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SjcEBooking.DomainService.Repositories;

namespace SjcEBooking.Application.WhsOrder.Job
{
    /// <summary>
    /// Shipping Order Request Unlock 邮件通知
    /// </summary>
    public class SendWhsOrderUnlockEmailJob : AsyncBackgroundJob<SendWhsOrderUnlockEmailJobArgs>, ITransientDependency
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;

        public SendWhsOrderUnlockEmailJob(IRepositoryService repositoryService, IEmailSender emailSender, IConfiguration configuration)
        {
            _repositoryService = repositoryService;
            _emailSender = emailSender;
            _configuration = configuration;
        }

        public override async Task ExecuteAsync(SendWhsOrderUnlockEmailJobArgs args)
        {
            try
            {
                Logger.Info(
                    $"[WHS Unlock Email] Job started. " +
                    $"OrderPk={args?.order_pk}, " +
                    $"RequestId={args?.request_id}");

                #region 1. 参数校验

                if (args == null || string.IsNullOrWhiteSpace(args.order_pk))
                {
                    throw new AppException("Order PK cannot be empty.");
                }

                #endregion

                #region 2. 查询 EBooking Order

                var order = await _repositoryService
                    .EbookingWhsOrderRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x => x.pk == args.order_pk);

                if (order == null)
                {
                    throw new AppException($"EBooking Shipping Order not found: {args.order_pk}");
                }

                #endregion

                #region 3. 查询 Warehouse

                string warehouseCode = string.Empty;

                if (!string.IsNullOrWhiteSpace(order.wso_warehouse_pk))
                {
                    var warehouse = await _repositoryService
                        .WhsWarehouseRepository
                        .GetAllReadonly()
                        .FirstOrDefaultAsync(x => x.pk == order.wso_warehouse_pk);

                    warehouseCode = warehouse?.warehouse_code ?? string.Empty;
                }

                #endregion

                #region 4. 查询申请人

                string requestUserName = string.Empty;

                if (args.user_id.HasValue)
                {
                    var user = await _repositoryService
                        .SysUserRepository
                        .GetAllReadonly()
                        .FirstOrDefaultAsync(x => x.Id == args.user_id.Value);

                    requestUserName = user?.full_name ?? string.Empty;
                }

                #endregion

                #region 5. 收件人配置
                const string defaultRecipient = "y19529885706@163.com";

                var recipients = _configuration[
                    "WhsOrderUnlockEmail:Recipients"];

                if (string.IsNullOrWhiteSpace(recipients))
                {
                    recipients = defaultRecipient;
                }


                #endregion

                #region 6. 生成邮件

                var orderNo = !string.IsNullOrWhiteSpace(order.wso_consign_no)
                        ? order.wso_consign_no
                        : order.wso_temp_number;

                using (var message = new MailMessage())
                {
                    // 支持多个邮箱，用逗号或分号分隔
                    foreach (var email in recipients.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        message.To.Add(email.Trim());
                    }

                    if (message.To.Count == 0)
                    {
                        throw new AppException("WHS Order Unlock email recipients are empty.");
                    }

                    message.Subject = $"[EBooking] Shipping Order Unlock Request - {orderNo}";

                    message.Body = BuildEmailBody(
                        orderNo,
                        order.wso_booking_reference,
                        warehouseCode,
                        order.wso_market,
                        requestUserName,
                        "Pending Approve",
                          args.request_time);

                    message.SubjectEncoding = Encoding.UTF8;
                    message.BodyEncoding = Encoding.UTF8;
                    message.IsBodyHtml = true;

                    #region 发送邮件并记录日志

                    try
                    {
                        Logger.Info(
                            $"[WHS Unlock Email] Sending email. " +
                            $"OrderPk={args.order_pk}, " +
                            $"To={string.Join(";", message.To.Select(x => x.Address))}, " +
                            $"Subject={message.Subject}");

                        await _emailSender.SendAsync(message);

                        Logger.Info(
                            $"[WHS Unlock Email] SMTP send completed. " +
                            $"OrderPk={args.order_pk}, " +
                            $"RequestId={args.request_id}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(
                            $"[WHS Unlock Email] Send failed. " +
                            $"OrderPk={args.order_pk}, " +
                            $"RequestId={args.request_id}",
                            ex);

                        throw;
                    }

                    #endregion
                }

                #endregion
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"[WHS Unlock Email] Job failed. " +
                    $"OrderPk={args?.order_pk}, " +
                    $"RequestId={args?.request_id}, " +
                    $"Error={ex.Message}",
                    ex);

                throw;
            }
        }

        /// <summary>
        /// 构建 Request Unlock 邮件内容
        /// </summary>
        private static string BuildEmailBody(
            string orderNo,
            string bookingReference,
            string warehouseCode,
            string market,
            string requestUserName,
            string status,
    DateTime requestTime)
        {
            var sb = new StringBuilder();

            sb.Append(
                "<!DOCTYPE html><html><body " +
                "style='font-family:Arial,sans-serif;" +
                "font-size:14px;color:#222;'>");

            sb.Append("<p>Dear WMS Team,</p>");

            sb.Append(
                "<p>A Shipping Order unlock request has been " +
                "submitted through the EBooking Portal.</p>");

            sb.Append(
                "<p>Please review and approve the request " +
                "in the WMS system.</p>");

            sb.Append(
                "<table border='1' cellpadding='8' " +
                "cellspacing='0' width='650' " +
                "style='border-collapse:collapse;" +
                "border-color:#4190de;'>");

            sb.Append(
                "<tr style='background-color:#4190de;color:white;'>" +
                "<th colspan='2'>Shipping Order Unlock Request</th>" +
                "</tr>");

            AppendRow(sb, "Shipping Order No.", orderNo);
            //AppendRow(sb, "Booking Reference", bookingReference);
            AppendRow(sb, "Warehouse", warehouseCode);
            AppendRow(sb, "Market", market);
            AppendRow(sb, "Requested By", requestUserName);
            AppendRow(sb, "Request Time", requestTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //AppendRow(sb, "Request Status", status);

            sb.Append("</table>");

            //sb.Append(
            //    "<p><b>Action Required:</b> " +
            //    "Please log in to WMS and review " +
            //    "the pending unlock request.</p>");

            sb.Append(
                "<p>This is an automated notification. " +
                "Please do not reply to this email.</p>");

            sb.Append("<p>Best regards,</p>");
            sb.Append("<p>EBooking System</p>");

            sb.Append("</body></html>");

            return sb.ToString();
        }

        private static void AppendRow(
            StringBuilder sb,
            string label,
            string value)
        {
            sb.Append("<tr>");

            sb.Append(
                "<td style='background-color:#f2f2f2;" +
                "font-weight:bold;width:200px;'>" +
                WebUtility.HtmlEncode(label ?? string.Empty) +
                "</td>");

            sb.Append(
                "<td>" +
                WebUtility.HtmlEncode(value ?? string.Empty) +
                "</td>");

            sb.Append("</tr>");
        }
    }
}
