namespace SwetcheCorporate.Application.DTOs;

public record ChangePasswordDto(string CurrentPassword, string NewPassword);

public record UserProfileDto(
    string SwetcheID,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string BVN,
    string NIN,
    string Role,
    DateTime JoinedDate
);
