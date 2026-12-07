using System;

namespace UserModule.Application.DTOs.Authentication;


public record GetCurrentUserResponseDto(
    string Id,
    string FirstName,
    string LastName,
    string Email,
    string UserName
);