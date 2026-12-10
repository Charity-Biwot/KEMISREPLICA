
namespace KemisOnboarding.Api.Models;

public class Learner
{
    public int Id { get; set; }

    public int InstitutionId { get; set; }

    public Institution Institution { get; set; } = null!;

    // Unique Learner Identifier: KEN-YYYY-CC-XXXXXXXX-D
    public string? Uli { get; set; }

    public string AdmissionNumber { get; set; } = "";

    public string Grade { get; set; } = "";

    public string? KnecAssessmentNumber { get; set; }

    public string FirstName { get; set; } = "";

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = "";

    public DateTime DateOfBirth { get; set; }

    public string Gender { get; set; } = "";

    public string CountyOfBirth { get; set; } = "";

    public string SubCountyOfBirth { get; set; } = "";

    public string? LocationOfBirth { get; set; }

    public string? BirthCertificateNumber { get; set; }

    public string? CitizenshipStatus { get; set; }

    public string? PassportPhotoPath { get; set; }

    public string? BirthCertificateDocumentPath { get; set; }

    public bool? IsOrphan { get; set; }

    public bool HasSpecialNeeds { get; set; }

    public string? SpecialNeedsType { get; set; }

    public string? FatherFullName { get; set; }

    public string? FatherPhoneNumber { get; set; }

    public string? FatherIdDocumentPath { get; set; }

    public string? MotherFullName { get; set; }

    public string? MotherPhoneNumber { get; set; }

    public string? MotherIdDocumentPath { get; set; }

    public string? GuardianFullName { get; set; }

    public string? GuardianIdNumber { get; set; }

    public string? GuardianPhoneNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}