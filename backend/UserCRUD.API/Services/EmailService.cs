using UserCRUD.API.Models;
using UserCRUD.API.Repositories;

namespace UserCRUD.API.Services
{
    public class EmailService
    {
        private readonly EmailRepository _emailRepository;
        private readonly ILogger<EmailService> _logger;

        public EmailService(EmailRepository emailRepository, ILogger<EmailService> logger)
        {
            _emailRepository = emailRepository;
            _logger = logger;
        }

        public async Task<EmailResponse> SendEmailAsync(EmailRequest emailRequest)
        {
            try
            {
                _logger.LogInformation($"Sending email to: {string.Join(", ", emailRequest.To)}");

                // Validate recipients
                if (emailRequest.To == null || !emailRequest.To.Any())
                {
                    return new EmailResponse
                    {
                        Success = false,
                        Message = "At least one recipient is required"
                    };
                }

                // Log email before sending
                var emailLogId = await _emailRepository.LogEmailRequestAsync(emailRequest);

                // Send email using Database Mail
                var toRecipients = string.Join(";", emailRequest.To);
                var ccRecipients = emailRequest.Cc != null && emailRequest.Cc.Any()
                    ? string.Join(";", emailRequest.Cc)
                    : null;
                var bccRecipients = emailRequest.Bcc != null && emailRequest.Bcc.Any()
                    ? string.Join(";", emailRequest.Bcc)
                    : null;

                var result = await _emailRepository.SendEmailViaDatabaseMailAsync(
                    toRecipients,
                    emailRequest.Subject,
                    emailRequest.Body,
                    emailRequest.IsHtml,
                    ccRecipients,
                    bccRecipients
                );

                if (result)
                {
                    await _emailRepository.UpdateEmailLogStatusAsync(emailLogId, "Sent", null);

                    _logger.LogInformation($"Email sent successfully. Log ID: {emailLogId}");

                    return new EmailResponse
                    {
                        Success = true,
                        Message = "Email sent successfully",
                        EmailId = emailLogId
                    };
                }
                else
                {
                    await _emailRepository.UpdateEmailLogStatusAsync(emailLogId, "Failed", "Failed to send via Database Mail");

                    return new EmailResponse
                    {
                        Success = false,
                        Message = "Failed to send email via Database Mail"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
                return new EmailResponse
                {
                    Success = false,
                    Message = $"Error sending email: {ex.Message}"
                };
            }
        }

        public async Task<EmailResponse> SendEmailWithAttachmentsAsync(EmailRequest emailRequest, List<IFormFile> attachments)
        {
            try
            {
                _logger.LogInformation($"Sending email with attachments to: {string.Join(", ", emailRequest.To)}");

                // Log email before sending
                var emailLogId = await _emailRepository.LogEmailRequestAsync(emailRequest);

                // Save attachments to database
                if (attachments != null && attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        await _emailRepository.SaveAttachmentAsync(emailLogId, attachment);
                    }
                }

                // Send email using Database Mail
                var toRecipients = string.Join(";", emailRequest.To);
                var ccRecipients = emailRequest.Cc != null && emailRequest.Cc.Any()
                    ? string.Join(";", emailRequest.Cc)
                    : null;
                var bccRecipients = emailRequest.Bcc != null && emailRequest.Bcc.Any()
                    ? string.Join(";", emailRequest.Bcc)
                    : null;

                var result = await _emailRepository.SendEmailViaDatabaseMailAsync(
                    toRecipients,
                    emailRequest.Subject,
                    emailRequest.Body,
                    emailRequest.IsHtml,
                    ccRecipients,
                    bccRecipients
                );

                if (result)
                {
                    await _emailRepository.UpdateEmailLogStatusAsync(emailLogId, "Sent", null);

                    _logger.LogInformation($"Email with attachments sent successfully. Log ID: {emailLogId}");

                    return new EmailResponse
                    {
                        Success = true,
                        Message = "Email with attachments sent successfully",
                        EmailId = emailLogId
                    };
                }
                else
                {
                    await _emailRepository.UpdateEmailLogStatusAsync(emailLogId, "Failed", "Failed to send via Database Mail");

                    return new EmailResponse
                    {
                        Success = false,
                        Message = "Failed to send email with attachments"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email with attachments");
                return new EmailResponse
                {
                    Success = false,
                    Message = $"Error sending email: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<EmailLogModel>> GetEmailHistoryAsync()
        {
            try
            {
                return await _emailRepository.GetEmailHistoryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting email history");
                return new List<EmailLogModel>();
            }
        }

        public async Task<bool> TestDatabaseMailAsync()
        {
            try
            {
                return await _emailRepository.TestDatabaseMailAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database Mail test failed");
                return false;
            }
        }
    }
}