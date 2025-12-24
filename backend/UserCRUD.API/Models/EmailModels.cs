namespace UserCRUD.API.Models
{
    public class EmailRequest
    {
        public List<string> To { get; set; } = new List<string>();
        public List<string>? Cc { get; set; }
        public List<string>? Bcc { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsHtml { get; set; }
    }

    public class EmailWithAttachmentsRequest
    {
        public string EmailData { get; set; } = string.Empty; // JSON string of EmailRequest
        public List<IFormFile>? Attachments { get; set; }
    }

    public class EmailResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? EmailId { get; set; }
    }

    public class EmailLogModel
    {
        public int Id { get; set; }
        public string Recipients { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsHtml { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public DateTime? SentDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}