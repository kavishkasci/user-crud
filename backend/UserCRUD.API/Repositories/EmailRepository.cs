using System.Data;
using Microsoft.Data.SqlClient;
using UserCRUD.API.Data;
using UserCRUD.API.Models;

namespace UserCRUD.API.Repositories
{
    public class EmailRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public EmailRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<int> LogEmailRequestAsync(EmailRequest emailRequest)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_LogEmailRequest", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Recipients", string.Join(";", emailRequest.To));
            cmd.Parameters.AddWithValue("@Subject", emailRequest.Subject);
            cmd.Parameters.AddWithValue("@Body", emailRequest.Body);
            cmd.Parameters.AddWithValue("@IsHtml", emailRequest.IsHtml);
            cmd.Parameters.AddWithValue("@Status", "Pending");

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateEmailLogStatusAsync(int emailLogId, string status, string? errorMessage)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_UpdateEmailLogStatus", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmailLogId", emailLogId);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@ErrorMessage", (object?)errorMessage ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task SaveAttachmentAsync(int emailLogId, IFormFile attachment)
        {
            using var memoryStream = new MemoryStream();
            await attachment.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();

            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_SaveEmailAttachment", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmailLogId", emailLogId);
            cmd.Parameters.AddWithValue("@FileName", attachment.FileName);
            cmd.Parameters.Add(new SqlParameter("@FileContent", SqlDbType.VarBinary, -1) { Value = fileBytes });
            cmd.Parameters.AddWithValue("@ContentType", attachment.ContentType);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<EmailLogModel>> GetEmailHistoryAsync()
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_GetEmailHistory", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();
            var list = new List<EmailLogModel>();

            while (await reader.ReadAsync())
            {
                list.Add(new EmailLogModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Recipients = reader.GetString(reader.GetOrdinal("Recipients")),
                    Subject = reader.GetString(reader.GetOrdinal("Subject")),
                    Body = reader.GetString(reader.GetOrdinal("Body")),
                    IsHtml = reader.GetBoolean(reader.GetOrdinal("IsHtml")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    ErrorMessage = reader.IsDBNull(reader.GetOrdinal("ErrorMessage"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("ErrorMessage")),
                    SentDate = reader.IsDBNull(reader.GetOrdinal("SentDate"))
                        ? null
                        : reader.GetDateTime(reader.GetOrdinal("SentDate")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                });
            }

            return list;
        }

        public async Task<bool> SendEmailViaDatabaseMailAsync(
            string recipients,
            string subject,
            string body,
            bool isHtml,
            string? cc = null,
            string? bcc = null)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("msdb.dbo.sp_send_dbmail", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@profile_name", "SQLEmail");
            cmd.Parameters.AddWithValue("@recipients", recipients);
            cmd.Parameters.AddWithValue("@subject", subject);
            cmd.Parameters.AddWithValue("@body", body);

            if (!string.IsNullOrEmpty(cc))
            {
                cmd.Parameters.AddWithValue("@copy_recipients", cc);
            }

            if (!string.IsNullOrEmpty(bcc))
            {
                cmd.Parameters.AddWithValue("@blind_copy_recipients", bcc);
            }

            if (isHtml)
            {
                cmd.Parameters.AddWithValue("@body_format", "HTML");
            }

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TestDatabaseMailAsync()
        {
            try
            {
                using var conn = _dbFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("msdb.dbo.sp_send_dbmail", (SqlConnection)conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@profile_name", "SQLEmail");
                cmd.Parameters.AddWithValue("@recipients", "test@example.com");
                cmd.Parameters.AddWithValue("@subject", "Database Mail Test");
                cmd.Parameters.AddWithValue("@body", "This is a test email from Database Mail.");

                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}