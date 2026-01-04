namespace RequestApprovalApi.Models;

public class RequestApprovalHistory
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int ApproverId { get; set; }
    public string ApproverRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTime ActionDate { get; set; } = DateTime.UtcNow;

    public RequestItem? Request { get; set; }
    public User? Approver { get; set; }
}
