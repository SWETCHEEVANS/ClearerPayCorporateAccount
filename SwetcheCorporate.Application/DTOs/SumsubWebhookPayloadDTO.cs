namespace SwetcheCorporate.Application.DTOs
{
    public class SumsubWebhookPayload
    {
        public string Type { get; set; } = string.Empty; // e.g., "applicantReviewed"
        public string ApplicantId { get; set; } = string.Empty;
        public string ExternalUserId { get; set; } = string.Empty; // This will hold your Stakeholder Guid string!
        public ReviewResult? ReviewResult { get; set; }
    }

    public class ReviewResult
    {
        public string ReviewAnswer { get; set; } = string.Empty; // "GREEN" for pass, "RED" for fail
        public string? RejectLabels { get; set; }
        public string? ModerationComment { get; set; }
    }
}