using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RequestApprovalApi.Data;
using RequestApprovalApi.Dtos;
using RequestApprovalApi.Models;

namespace RequestApprovalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private static readonly Dictionary<string, string> StepToRole = new()
    {
        ["G4_ASSY"] = "ASSY_G4",
        ["G5_MFE"] = "MFE_G5",
        ["PIC_MFE"] = "MFE_PIC"
    };

    private readonly RequestApprovalContext _context;

    public RequestsController(RequestApprovalContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RequestSummaryDto>>> GetRequests([FromQuery] string role, [FromQuery] int userId)
    {
        var query = _context.Requests
            .AsNoTracking()
            .Include(r => r.Creator)
            .AsQueryable();

        if (role == "ASSY_G3")
        {
            query = query.Where(r => r.CreatedBy == userId);
        }
        else if (StepToRole.ContainsValue(role))
        {
            var step = StepToRole.First(kv => kv.Value == role).Key;
            query = query.Where(r => r.CurrentStep == step && r.Status != "REJECTED" && r.Status != "APPROVED");
        }

        var result = await query
            .OrderByDescending(r => r.CreatedDate)
            .Select(r => new RequestSummaryDto(
                r.Id,
                r.MucDich,
                r.CurrentStep,
                r.Status,
                r.Creator != null ? r.Creator.Username : string.Empty,
                r.CreatedDate))
            .ToListAsync();

        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RequestDetailDto>> GetDetail(int id)
    {
        var request = await _context.Requests
            .Include(r => r.Creator)
            .Include(r => r.Histories)
            .ThenInclude(h => h.Approver)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null)
        {
            return NotFound();
        }

        var summary = request.ToSummaryDto();
        var history = request.Histories
            .OrderByDescending(h => h.ActionDate)
            .Select(h => new RequestHistoryDto(
                h.Approver?.Username ?? string.Empty,
                h.ApproverRole,
                h.Action,
                h.Comment,
                h.ActionDate));

        return new RequestDetailDto(summary, history);
    }

    [HttpPost]
    public async Task<ActionResult<RequestSummaryDto>> Create([FromQuery] int userId, [FromBody] CreateRequestDto dto)
    {
        var creator = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);
        if (creator is null || creator.Role != "ASSY_G3")
        {
            return Forbid();
        }

        var request = new RequestItem
        {
            MucDich = dto.MucDich,
            NoiDung = dto.NoiDung,
            PhongBan = creator.Department,
            CreatedBy = creator.UserId,
            CreatedDate = DateTime.UtcNow,
            CurrentStep = "G4_ASSY",
            Status = "CREATED"
        };

        await _context.Requests.AddAsync(request);
        await _context.SaveChangesAsync();

        var summary = request.ToSummaryDto() with { CreatedByName = creator.Username };
        return CreatedAtAction(nameof(GetDetail), new { id = request.Id }, summary);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, [FromQuery] int userId, [FromBody] ApproveRequestDto dto)
    {
        if (dto.Action != "APPROVE" && dto.Action != "REJECT")
        {
            return BadRequest("Action must be APPROVE or REJECT");
        }

        var request = await _context.Requests.FirstOrDefaultAsync(r => r.Id == id);
        var approver = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);

        if (request is null || approver is null)
        {
            return NotFound();
        }

        if (!StepToRole.TryGetValue(request.CurrentStep, out var expectedRole) || expectedRole != approver.Role)
        {
            return Forbid();
        }

        if (request.Status is "REJECTED" or "APPROVED")
        {
            return BadRequest("Request already closed");
        }

        // Determine next step when the action is approve.
        var nextStep = request.CurrentStep switch
        {
            "G4_ASSY" => "G5_MFE",
            "G5_MFE" => "PIC_MFE",
            "PIC_MFE" => "DONE",
            _ => request.CurrentStep
        };

        _context.RequestApprovalHistories.Add(new RequestApprovalHistory
        {
            RequestId = request.Id,
            ApproverId = approver.UserId,
            ApproverRole = approver.Role,
            Action = dto.Action,
            Comment = dto.Comment,
            ActionDate = DateTime.UtcNow
        });

        if (dto.Action == "APPROVE")
        {
            request.Status = nextStep == "DONE" ? "APPROVED" : "APPROVING";
            request.CurrentStep = nextStep;
        }
        else
        {
            request.Status = "REJECTED";
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("users")]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers([FromQuery] string requesterRole)
    {
        if (requesterRole != "ADMIN")
        {
            return Forbid();
        }

        var users = await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .ToListAsync();

        return users;
    }

    [HttpPut("users/{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromQuery] string requesterRole, [FromBody] User updated)
    {
        if (requesterRole != "ADMIN")
        {
            return Forbid();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        if (user is null)
        {
            return NotFound();
        }

        user.PasswordHash = updated.PasswordHash;
        user.Department = updated.Department;
        user.Level = updated.Level;
        user.Role = updated.Role;
        user.IsActive = updated.IsActive;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
