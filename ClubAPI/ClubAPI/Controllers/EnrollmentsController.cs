using System.Security.Claims;
using ClubAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController(EnrollmentService enrollmentService) : ControllerBase
{
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEnrollment(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue("sub")
                     ?? string.Empty;

        var (found, forbidden) = await enrollmentService.DeleteOwnAsync(id, userId);

        if (!found)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Заявку не знайдено");
        }

        if (forbidden)
        {
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Доступ заборонено",
                detail: "Скасувати можна лише власну заявку.");
        }

        return NoContent();
    }
}