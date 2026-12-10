
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KemisOnboarding.Api.Models;

namespace KemisOnboarding.Api.Controllers;

[ApiController]
[Route("api/education-levels")]
[Authorize(Roles = AppRoles.CDE + "," + AppRoles.HOI)]
public class EducationLevelController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<string>> GetEducationLevels()
    {
        var educationLevels = new List<string>
        {
            "Primary",
            "Junior School",
            "Senior School"
        };

        return Ok(educationLevels);
    }
}
