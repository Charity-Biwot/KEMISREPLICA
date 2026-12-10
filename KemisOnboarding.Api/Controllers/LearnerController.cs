using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KemisOnboarding.Api.Data;
using KemisOnboarding.Api.Dto;
using KemisOnboarding.Api.Models;
using KemisOnboarding.Api.Services;

namespace KemisOnboarding.Api.Controllers;

[ApiController]
[Route("api/learners")]
[Authorize(Roles = AppRoles.HOI)]
public class LearnerController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public LearnerController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/learners
    [HttpGet]
    public async Task<ActionResult<List<LearnerResponse>>> GetLearners(
        CancellationToken ct)
    {
        if (!TryGetInstitutionId(out var institutionId))
        {
            return Unauthorized(new
            {
                message = "Your account is not linked to an institution."
            });
        }

        var learners = await _db.Learners
            .AsNoTracking()
            .Where(l => l.InstitutionId == institutionId)
            .OrderBy(l => l.FirstName)
            .ThenBy(l => l.LastName)
            .ToListAsync(ct);

        return Ok(learners.Select(MapToResponse).ToList());
    }

    // GET: api/learners/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LearnerResponse>> GetLearner(
        int id,
        CancellationToken ct)
    {
        if (!TryGetInstitutionId(out var institutionId))
        {
            return Unauthorized(new
            {
                message = "Your account is not linked to an institution."
            });
        }

        var learner = await _db.Learners
            .AsNoTracking()
            .FirstOrDefaultAsync(
                l => l.Id == id && l.InstitutionId == institutionId,
                ct);

        if (learner == null)
        {
            return NotFound(new
            {
                message = "Learner not found."
            });
        }

        return Ok(MapToResponse(learner));
    }

    // POST: api/learners
    [HttpPost]
    public async Task<ActionResult<LearnerResponse>> RegisterLearner(
        [FromBody] CreateLearnerRequest request,
        CancellationToken ct)
    {
        if (!TryGetInstitutionId(out var institutionId))
        {
            return Unauthorized(new
            {
                message = "Your account is not linked to an institution."
            });
        }

        // Clean input values
        var admissionNumber = request.AdmissionNumber?.Trim() ?? "";
        var firstName = request.FirstName?.Trim() ?? "";

        var middleName = string.IsNullOrWhiteSpace(request.MiddleName)
            ? null
            : request.MiddleName.Trim();

        var lastName = request.LastName?.Trim() ?? "";
        var gender = request.Gender?.Trim() ?? "";
        var grade = request.Grade?.Trim() ?? "";

        var countyOfBirth = request.CountyOfBirth?.Trim() ?? "";
        var subCountyOfBirth = request.SubCountyOfBirth?.Trim() ?? "";

        var locationOfBirth = CleanOptional(request.LocationOfBirth);
        var knecAssessmentNumber = CleanOptional(request.KnecAssessmentNumber);
        var birthCertificateNumber = CleanOptional(request.BirthCertificateNumber);
        var citizenshipStatus = CleanOptional(request.CitizenshipStatus);

        var specialNeedsType = CleanOptional(request.SpecialNeedsType);

        // Validate required fields
        if (string.IsNullOrWhiteSpace(admissionNumber))
        {
            return BadRequest(new
            {
                message = "Admission number is required."
            });
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            return BadRequest(new
            {
                message = "First name is required."
            });
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return BadRequest(new
            {
                message = "Last name is required."
            });
        }

        if (request.DateOfBirth == default ||
            request.DateOfBirth.Date > DateTime.UtcNow.Date)
        {
            return BadRequest(new
            {
                message = "Please provide a valid date of birth."
            });
        }

        if (gender != "Male" && gender != "Female")
        {
            return BadRequest(new
            {
                message = "Gender must be Male or Female."
            });
        }

        if (string.IsNullOrWhiteSpace(grade))
        {
            return BadRequest(new
            {
                message = "Grade is required."
            });
        }

        if (string.IsNullOrWhiteSpace(countyOfBirth))
        {
            return BadRequest(new
            {
                message = "County of birth is required."
            });
        }

        if (string.IsNullOrWhiteSpace(subCountyOfBirth))
        {
            return BadRequest(new
            {
                message = "Sub-county of birth is required."
            });
        }

        if (request.HasSpecialNeeds &&
            string.IsNullOrWhiteSpace(specialNeedsType))
        {
            return BadRequest(new
            {
                message = "Please specify the learner's special needs type."
            });
        }

        if (!request.HasSpecialNeeds)
        {
            specialNeedsType = null;
        }

        // Validate institution linked to the logged-in HOI
        var institutionInfo = await _db.Institutions
            .AsNoTracking()
            .Where(i => i.Id == institutionId)
            .Select(i => new { i.County })
            .FirstOrDefaultAsync(ct);

        if (institutionInfo == null)
        {
            return Unauthorized(new
            {
                message = "The institution linked to your account no longer exists."
            });
        }

        // County code used in the ULI (null if the county name is not recognised)
        var countyCode = KenyaCounties.GetCode(institutionInfo.County);

        // Prevent duplicate admission numbers within the institution
        var admissionNumberExists = await _db.Learners
            .AnyAsync(
                l => l.InstitutionId == institutionId &&
                     l.AdmissionNumber == admissionNumber,
                ct);

        if (admissionNumberExists)
        {
            return Conflict(new
            {
                message = "This admission number is already registered in your institution."
            });
        }

        // Create learner
        var learner = new Learner
        {
            InstitutionId = institutionId,

            AdmissionNumber = admissionNumber,
            FirstName = firstName,
            MiddleName = middleName,
            LastName = lastName,

            DateOfBirth = DateTime.SpecifyKind(
                request.DateOfBirth.Date,
                DateTimeKind.Utc),

            Gender = gender,
            Grade = grade,

            CountyOfBirth = countyOfBirth,
            SubCountyOfBirth = subCountyOfBirth,
            LocationOfBirth = locationOfBirth,

            KnecAssessmentNumber = knecAssessmentNumber,
            BirthCertificateNumber = birthCertificateNumber,
            CitizenshipStatus = citizenshipStatus,

            IsOrphan = request.IsOrphan,

            HasSpecialNeeds = request.HasSpecialNeeds,
            SpecialNeedsType = specialNeedsType,

            FatherFullName = CleanOptional(request.FatherFullName),
            FatherPhoneNumber = CleanOptional(request.FatherPhoneNumber),

            MotherFullName = CleanOptional(request.MotherFullName),
            MotherPhoneNumber = CleanOptional(request.MotherPhoneNumber),

            GuardianFullName = CleanOptional(request.GuardianFullName),
            GuardianIdNumber = CleanOptional(request.GuardianIdNumber),
            GuardianPhoneNumber = CleanOptional(request.GuardianPhoneNumber),

            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Learners.Add(learner);

        const int maxUliAttempts = 5;

        for (var attempt = 1; ; attempt++)
        {
            // The learner is registered even if the county is not recognised;
            // the ULI is then filled in later by the backfill.
            if (countyCode != null)
            {
                learner.Uli = UliGenerator.Generate(DateTime.UtcNow.Year, countyCode);
            }

            try
            {
                await _db.SaveChangesAsync(ct);
                break;
            }
            catch (DbUpdateException ex) when (IsUliCollision(ex) && attempt < maxUliAttempts)
            {
                // Extremely unlikely: loop again with a new random sequence.
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Unable to save the learner. Please check the admission number and try again."
                });
            }
        }

        var response = MapToResponse(learner);

        return CreatedAtAction(
            nameof(GetLearner),
            new { id = learner.Id },
            response);
    }

    // Convert database entity to API response
    private static LearnerResponse MapToResponse(Learner learner)
    {
        return new LearnerResponse(
            learner.Id,
            learner.InstitutionId,
            learner.AdmissionNumber,
            learner.FirstName,
            learner.MiddleName,
            learner.LastName,
            learner.DateOfBirth,
            learner.Gender,
            learner.Grade,

            learner.CountyOfBirth,
            learner.SubCountyOfBirth,
            learner.LocationOfBirth,

            learner.KnecAssessmentNumber,
            learner.BirthCertificateNumber,
            learner.CitizenshipStatus,

            learner.IsOrphan,

            learner.HasSpecialNeeds,
            learner.SpecialNeedsType,

            learner.FatherFullName,
            learner.FatherPhoneNumber,

            learner.MotherFullName,
            learner.MotherPhoneNumber,

            learner.GuardianFullName,
            learner.GuardianIdNumber,
            learner.GuardianPhoneNumber,

            learner.PassportPhotoPath,
            learner.BirthCertificateDocumentPath,
            learner.FatherIdDocumentPath,
            learner.MotherIdDocumentPath,

            learner.IsActive,
            learner.CreatedAt,
            learner.Uli
        );
    }

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // True when the save failed because the generated ULI already exists
    private static bool IsUliCollision(DbUpdateException ex)
    {
        return ex.InnerException is Npgsql.PostgresException pg
            && pg.SqlState == "23505"
            && (pg.ConstraintName?.Contains("Uli", StringComparison.OrdinalIgnoreCase) ?? false);
    }

    // Get institution ID from the logged-in HOI's JWT
    private bool TryGetInstitutionId(out int institutionId)
    {
        institutionId = 0;

        var claimValue = User.FindFirst("institutionId")?.Value;

        return int.TryParse(claimValue, out institutionId)
            && institutionId > 0;
    }
}