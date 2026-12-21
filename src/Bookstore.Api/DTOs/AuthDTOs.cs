using System.ComponentModel.DataAnnotations;

namespace Bookstore.Api.DTOs;

public record AuthRequest(
    [Required] string Username,
    [Required] string Password
);

public record RegisterRequest(
    [Required, MinLength(3), MaxLength(50)] string Username,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [Required] string FullName,
    string? Phone
);

public record AuthResponse(
    string Token,
    string TokenType,
    long UserId,
    string Username,
    string Email,
    string FullName,
    string Role,
    int AvailableGiftPoints
);

public record UserDTO(
    long Id,
    string Username,
    string Email,
    string FullName,
    string? Phone,
    string Role,
    List<AddressDTO> Addresses,
    int AvailableGiftPoints
);

public record AddressDTO(
    long Id,
    [Required] string RecipientName,
    [Required] string Street,
    [Required] string City,
    [Required] string State,
    [Required] string PostalCode,
    string? Country,
    bool IsDefault
);
