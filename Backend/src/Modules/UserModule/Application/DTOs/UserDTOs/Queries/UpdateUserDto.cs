namespace UserModule.Application.DTOs.UserDTOs.Requests;

using System.ComponentModel.DataAnnotations;

public record UpdateUserDto(
    [Required]
    // [StringLength(, MinimumLength = 2)]
    string FirstName,

    [Required]
    [StringLength(50, MinimumLength = 2)]
    string LastName,

    [Phone]
    string? PhoneNumber,

    [Required]
    [EmailAddress]
    [StringLength(256)]
    string Email,

    DateOnly? Birthday
);