namespace SwetcheCorporate.Application.DTOs;

public record LoginRequestDto(string Email, string Password);

// Only FullName, PhoneNumber, and Email as requested
public record UpdateUserDto(
    string FirstName,
    string LastName,
    string Othernames,
    string PhoneNumber,
    string Email,
    string? Role
);

public record AuthResponseDto(
    string SwetcheID,
    string FirstName,
    string LastName,
    string Othernames,
    string Email,
    string Token,
    string? Role // Handled at the Application level
);

public record SendOtpRequest(string Email);

public record ValidateOtpRequest(string Email, string Code, string Purpose);
