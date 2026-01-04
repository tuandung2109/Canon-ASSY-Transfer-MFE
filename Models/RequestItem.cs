namespace RequestApprovalApi.Models;

public class RequestItem
{
    public int Id { get; set; }
    public string MucDich { get; set; } = string.Empty;
    public string PhongBan { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public int CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public string CurrentStep { get; set; } = "G4_ASSY";
    public string Status { get; set; } = "CREATED";

    public User? Creator { get; set; }
    public ICollection<RequestApprovalHistory> Histories { get; set; } = new List<RequestApprovalHistory>();
}
