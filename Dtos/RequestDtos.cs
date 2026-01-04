using RequestApprovalApi.Models;

namespace RequestApprovalApi.Dtos;

public record RequestSummaryDto(int Id, string MucDich, string CurrentStep, string Status, string CreatedByName, DateTime CreatedDate);

public record RequestHistoryDto(string Approver, string ApproverRole, string Action, string? Comment, DateTime ActionDate);

public record RequestDetailDto(RequestSummaryDto Request, IEnumerable<RequestHistoryDto> History);

public record CreateRequestDto(string MucDich, string NoiDung);

public record ApproveRequestDto(string Action, string? Comment);

public static class RequestDtoExtensions
{
    public static RequestSummaryDto ToSummaryDto(this RequestItem request)
    {
        var creatorName = request.Creator?.Username ?? string.Empty;
        return new RequestSummaryDto(request.Id, request.MucDich, request.CurrentStep, request.Status, creatorName, request.CreatedDate);
    }
}
