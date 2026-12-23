using System.Security.Claims;
using ClubAPI.Models.DTO;
using ClubAPI.Services;
using ClubAPI.Validation;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClubsController(
    ClubService clubService,
    EnrollmentService enrollmentService,
    IValidator<CreateUpdateClubDto> clubValidator,
    IValidator<CreateEnrollmentDto> enrollmentValidator
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<ClubDto>>> GetClubs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        [FromQuery] string? category = null,
        [FromQuery] DayOfWeek? day = null,
        [FromQuery] bool? onlyFree = null)
    {
        var pageRequest = new PageRequest<ClubFilter>
        {
            Page = page,
            PageSize = pageSize,
            Filter = new ClubFilter
            {
                Category = category,
                Day = day,
                OnlyFree = onlyFree
            }
        };

        var validator = new PageRequestValidator<ClubFilter>();
        var validation = await validator.ValidateAsync(pageRequest);
        if (!validation.IsValid)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Некоректні параметри пагінації",
                detail: string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await clubService.GetPagedAsync(pageRequest);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClubDto>> GetClub(int id)
    {
        var club = await clubService.GetByIdAsync(id);
        if (club == null)
        {
            return NotFound();
        }

        return Ok(club);
    }
    
    [HttpGet("popular")]
    public async Task<ActionResult<List<ClubDto>>> GetPopularClubs()
    {
        var clubs = await clubService.GetPopularAsync(3);
        return Ok(clubs);
    }

    [HttpPost]
    public async Task<ActionResult<ClubDto>> CreateClub([FromBody] CreateUpdateClubDto dto)
    {
        var validationResult = await clubValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var createdClub = await clubService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetClub), new { id = createdClub.Id }, createdClub);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateClub(int id, [FromBody] CreateUpdateClubDto dto)
    {
        var validationResult = await clubValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        var (found, capacityConflict) = await clubService.UpdateAsync(id, dto);
        
        if (!found)
        {
            return Problem(statusCode: 404, title: "Гурток не знайдено");
        }

        if (capacityConflict)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфлікт місткості",
                detail: "Не можна зменшити кількість місць нижче за кількість уже поданих заявок.");
        }
        
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteClub(int id)
    {
        var deleted = await clubService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:int}/enrollments")]
    public async Task<ActionResult<EnrollmentDto>> CreateEnrollment(int id, [FromBody] CreateEnrollmentDto dto)
    {
        var validationResult = await enrollmentValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue("sub")
                     ?? string.Empty;

        var studentName = User.FindFirst("display_name")?.Value
                          ?? User.Identity?.Name
                          ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(studentName))
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Некоректний токен",
                detail: "У токені відсутні дані користувача.");
        }

        var (result, enrollment) = await enrollmentService.CreateAsync(id, dto, userId, studentName);

        return result switch
        {
            EnrollmentResult.ClubNotFound => Problem(statusCode: 404, title: "Гурток не знайдено"),
            EnrollmentResult.NoSpotsLeft => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Немає вільних місць",
                detail: "У цьому гуртку вже зайняті всі місця."),
            EnrollmentResult.DuplicateStudent => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Повторний запис",
                detail: "Цей учень уже записаний на цей гурток."),
            _ => StatusCode(StatusCodes.Status201Created, enrollment)
        };
    }

    [HttpGet("{id:int}/enrollments")]
    public async Task<ActionResult<List<EnrollmentDto>>> GetEnrollments(int id)
    {
        var (enrollments, clubExists) = await enrollmentService.GetByClubIdAsync(id);
        if (!clubExists)
        {
            return NotFound("Гурток з таким ID не знайдено.");
        }

        return Ok(enrollments);
    }
}