using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RequestApprovalApi.Data;
using RequestApprovalApi.Dtos;

namespace RequestApprovalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RequestApprovalContext _context;

    public AuthController(RequestApprovalContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.PasswordHash == request.Password && u.IsActive);

        if (user is null)
        {
            return Unauthorized();
        }

        return new LoginResponseDto(user.UserId, user.Username, user.Role, user.Department, user.Level);
    }
}
