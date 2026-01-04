namespace RequestApprovalApi.Dtos;

public record LoginRequestDto(string Username, string Password);

public record LoginResponseDto(int UserId, string Username, string Role, string Department, string Level);
