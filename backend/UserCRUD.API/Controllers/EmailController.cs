using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UserCRUD.API.Models;
using UserCRUD.API.Services;

namespace UserCRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly EmailService _emailService;
        private readonly ILogger<EmailController> _logger;

        public EmailController(EmailService emailService, ILogger<EmailController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest emailRequest)
        {
            try
            {
                _logger.LogInformation($"Received email send request for: {string.Join(", ", emailRequest.To)}");

                var result = await _emailService.SendEmailAsync(emailRequest);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendEmail endpoint");
                return StatusCode(500, new EmailResponse
                {
                    Success = false,
                    Message = $"Internal server error: {ex.Message}"
                });
            }
        }

        [HttpPost("send-with-attachments")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 10485760)] // 10MB limit
        public async Task<IActionResult> SendEmailWithAttachments([FromForm] EmailWithAttachmentsRequest request)
        {
            try
            {
                _logger.LogInformation("Received email with attachments request");

                // Deserialize email data from JSON string
                var emailRequest = JsonSerializer.Deserialize<EmailRequest>(request.EmailData);

                if (emailRequest == null)
                {
                    return BadRequest(new EmailResponse
                    {
                        Success = false,
                        Message = "Invalid email data format"
                    });
                }

                var result = await _emailService.SendEmailWithAttachmentsAsync(
                    emailRequest,
                    request.Attachments?.ToList() ?? new List<IFormFile>()
                );

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendEmailWithAttachments endpoint");
                return StatusCode(500, new EmailResponse
                {
                    Success = false,
                    Message = $"Internal server error: {ex.Message}"
                });
            }
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetEmailHistory()
        {
            try
            {
                var history = await _emailService.GetEmailHistoryAsync();
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting email history");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var result = await _emailService.TestDatabaseMailAsync();

                return Ok(new
                {
                    Success = result,
                    Message = result
                        ? "Database Mail connection test successful"
                        : "Database Mail connection test failed"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing Database Mail connection");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error testing connection: {ex.Message}"
                });
            }
        }
    }
}