
namespace KemisOnboarding.Api.Dto;

public record CreateLearnerRequest(
    string AdmissionNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateTime DateOfBirth,
    string Gender,
    string Grade,

    string CountyOfBirth,
    string SubCountyOfBirth,
    string? LocationOfBirth,

    string? KnecAssessmentNumber,
    string? BirthCertificateNumber,
    string? CitizenshipStatus,

    bool? IsOrphan,
    bool HasSpecialNeeds,
    string? SpecialNeedsType,

    string? FatherFullName,
    string? FatherPhoneNumber,
    string? MotherFullName,
    string? MotherPhoneNumber,

    string? GuardianFullName,
    string? GuardianIdNumber,
    string? GuardianPhoneNumber
);

public record LearnerResponse(
    int Id,
    int InstitutionId,
    string AdmissionNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateTime DateOfBirth,
    string Gender,
    string Grade,
    string CountyOfBirth,
    string SubCountyOfBirth,
    string? LocationOfBirth,
    string? KnecAssessmentNumber,
    string? BirthCertificateNumber,
    string? CitizenshipStatus,
    bool? IsOrphan,
    bool HasSpecialNeeds,
    string? SpecialNeedsType,
    string? FatherFullName,
    string? FatherPhoneNumber,
    string? MotherFullName,
    string? MotherPhoneNumber,
    string? GuardianFullName,
    string? GuardianIdNumber,
    string? GuardianPhoneNumber,
    string? PassportPhotoPath,
    string? BirthCertificateDocumentPath,
    string? FatherIdDocumentPath,
    string? MotherIdDocumentPath,
    bool IsActive,
    DateTime CreatedAt,
    string? Uli
);