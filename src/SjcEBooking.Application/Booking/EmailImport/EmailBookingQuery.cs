using Abp.Application.Services.Dto;
using Abp.Dependency;
using Facade;
using Microsoft.Data.SqlClient;
using SjcEBooking.DomainService.Share;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking.EmailImport
{
    public class EmailBookingQuery : ITransientDependency
    {
        public async Task<PagedResultDto<EmailBookingDto>> QueryPageAsync(EmailBookingPageInput input)
        {
            if (input.SkipCount < 0 || input.MaxResultCount < 1 || input.MaxResultCount > 100)
                throw new AppException("Invalid pagination parameters.");
            if (input.StartDate > input.EndDate)
                throw new AppException("Start date must not be later than end date.");

            await using var connection = OpenConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            const string emails = @"WITH emails AS (
    SELECT id, email_id, sender, subject, email_receive_date, email_size,
           ROW_NUMBER() OVER (PARTITION BY email_id ORDER BY id DESC) AS rn
    FROM dbo.booking_extraction WHERE email_id IS NOT NULL
)";
            const string filter = @" FROM emails WHERE rn = 1
    AND (@start IS NULL OR email_receive_date >= @start)
    AND (@end IS NULL OR email_receive_date <= @end)";
            command.CommandText = emails + " SELECT COUNT(*)" + filter + ";" + emails +
                " SELECT id, email_id, sender, subject, email_receive_date, email_size" + filter +
                " ORDER BY id DESC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";
            command.Parameters.Add("@skip", SqlDbType.Int).Value = input.SkipCount;
            command.Parameters.Add("@take", SqlDbType.Int).Value = input.MaxResultCount;
            command.Parameters.Add("@start", SqlDbType.DateTime2).Value = (object)input.StartDate ?? DBNull.Value;
            command.Parameters.Add("@end", SqlDbType.DateTime2).Value = (object)input.EndDate ?? DBNull.Value;
            await using var reader = await command.ExecuteReaderAsync();
            await reader.ReadAsync();
            var total = reader.GetInt32(0);
            await reader.NextResultAsync();
            var items = new List<EmailBookingDto>();
            while (await reader.ReadAsync()) items.Add(ReadEmail(reader));
            return new PagedResultDto<EmailBookingDto>(total, items);
        }

        public async Task<EmailBookingDetailDto> DetailAsync(int emailId)
        {
            if (emailId <= 0) throw new AppException("Invalid email ID.");

            await using var connection = OpenConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = @"SELECT TOP (1) id, email_id, sender, subject, email_receive_date, email_size, email_content
FROM dbo.booking_extraction WHERE email_id = @emailId ORDER BY id DESC;
SELECT id, file_name, content_type, file_ext, file_size, storage_path, is_image, ocr_used, extract_status
FROM dbo.email_attachment WHERE email_id = @emailId ORDER BY id;";
            command.Parameters.Add("@emailId", SqlDbType.Int).Value = emailId;
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) throw new AppException("Email not found.");
            var email = ReadEmail(reader);
            var detail = new EmailBookingDetailDto
            {
                id = email.id,
                email_id = email.email_id,
                sender = email.sender,
                subject = email.subject,
                email_receive_date = email.email_receive_date,
                email_size = email.email_size,
                email_content = reader.IsDBNull(6) ? null : reader.GetString(6)
            };
            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                detail.attachments.Add(new EmailBookingAttachmentDto
                {
                    id = reader.GetInt32(0),
                    file_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                    content_type = reader.IsDBNull(2) ? null : reader.GetString(2),
                    file_ext = reader.IsDBNull(3) ? null : reader.GetString(3),
                    file_size = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    storage_path = reader.IsDBNull(5) ? null : reader.GetString(5),
                    is_image = !reader.IsDBNull(6) && reader.GetBoolean(6),
                    ocr_used = !reader.IsDBNull(7) && reader.GetBoolean(7),
                    extract_status = reader.IsDBNull(8) ? null : reader.GetString(8)
                });
            }
            return detail;
        }

        public async Task<EmailBookingAttachmentDownloadDto> DownloadAttachmentAsync(int attachmentId)
        {
            if (attachmentId <= 0) throw new AppException("Invalid attachment ID.");

            await using var connection = OpenConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = @"SELECT file_name, content_type, storage_path
FROM dbo.email_attachment WHERE id = @attachmentId;";
            command.Parameters.Add("@attachmentId", SqlDbType.Int).Value = attachmentId;
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) throw new AppException("Email attachment not found.");

            var fileName = reader.IsDBNull(0) ? null : reader.GetString(0);
            var contentType = reader.IsDBNull(1) ? null : reader.GetString(1);
            var storagePath = reader.IsDBNull(2) ? null : reader.GetString(2);
            if (string.IsNullOrWhiteSpace(storagePath) || !File.Exists(storagePath))
                throw new AppException("Email attachment file not found.");

            return new EmailBookingAttachmentDownloadDto
            {
                file_name = fileName,
                content_type = contentType,
                content = await File.ReadAllBytesAsync(storagePath)
            };
        }

        private SqlConnection OpenConnection()
        {
            return new SqlConnection(SjcEBookingConsts.EmailBookingSourceConnectionString);
        }

        private static EmailBookingDto ReadEmail(SqlDataReader reader) => new EmailBookingDto
        {
            id = reader.GetInt32(0),
            email_id = reader.GetInt32(1),
            sender = reader.IsDBNull(2) ? null : reader.GetString(2),
            subject = reader.IsDBNull(3) ? null : reader.GetString(3),
            email_receive_date = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
            email_size = reader.IsDBNull(5) ? null : Convert.ToInt64(reader.GetValue(5))
        };
    }

    public class EmailBookingPageInput
    {
        public int SkipCount { get; set; }
        public int MaxResultCount { get; set; } = 10;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class EmailBookingDto
    {
        public int id { get; set; }
        public int email_id { get; set; }
        public string sender { get; set; }
        public string subject { get; set; }
        public DateTime? email_receive_date { get; set; }
        public long? email_size { get; set; }
    }

    public class EmailBookingDetailDto : EmailBookingDto
    {
        public string email_content { get; set; }
        public List<EmailBookingAttachmentDto> attachments { get; set; } = new List<EmailBookingAttachmentDto>();
    }

    public class EmailBookingAttachmentDto
    {
        public int id { get; set; }
        public string file_name { get; set; }
        public string content_type { get; set; }
        public string file_ext { get; set; }
        public int? file_size { get; set; }
        public string storage_path { get; set; }
        public bool is_image { get; set; }
        public bool ocr_used { get; set; }
        public string extract_status { get; set; }
    }

    public class EmailBookingAttachmentDownloadDto
    {
        public string file_name { get; set; }
        public string content_type { get; set; }
        public byte[] content { get; set; }
    }
}
