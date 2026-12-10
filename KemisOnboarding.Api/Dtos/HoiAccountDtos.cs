namespace KemisOnboarding.Api.Dto;

public record ApprovedInstitutionForHoiDto(
    int Id,
    string Name,
    string Uic,
    string County,
    string SubCounty
);

public record CreateHoiAccountRequest(
    int InstitutionId,
    string FullName,
    string Email,
    string Password
);

public record HoiAccountResponse(
    Guid UserId,
    int InstitutionId,
    string InstitutionName,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAt
);