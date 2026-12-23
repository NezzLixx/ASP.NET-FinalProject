using AutoMapper;
using ClubAPI.Data;
using ClubAPI.Models;
using ClubAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace ClubAPI.Services;

public class EnrollmentService(ClubsDbContext dbContext, IMapper mapper)
{
    public async Task<(EnrollmentResult Result, EnrollmentDto? Enrollment)> CreateAsync(
        int clubId,
        CreateEnrollmentDto dto,
        string userId,
        string studentName)
    {
        var club = await dbContext.Clubs
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == clubId);

        if (club == null)
        {
            return (EnrollmentResult.ClubNotFound, null);
        }

        if (club.Enrollments.Count >= club.Capacity)
        {
            return (EnrollmentResult.NoSpotsLeft, null);
        }

        var normalizedName = studentName.Trim().ToLower();
        var isDuplicate = club.Enrollments.Any(e =>
            e.Grade == dto.Grade &&
            e.StudentName.Trim().ToLower() == normalizedName);

        if (isDuplicate)
        {
            return (EnrollmentResult.DuplicateStudent, null);
        }

        var enrollment = mapper.Map<Enrollment>(dto);
        enrollment.UserId = userId;
        enrollment.StudentName = studentName.Trim();
        enrollment.ClubId = clubId;
        enrollment.CreatedAt = DateTime.UtcNow;

        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync();

        return (EnrollmentResult.Success, mapper.Map<EnrollmentDto>(enrollment));
    }

    public async Task<(List<EnrollmentDto>? Enrollments, bool ClubExists)> GetByClubIdAsync(int clubId)
    {
        var clubExists = await dbContext.Clubs.AnyAsync(c => c.Id == clubId);
        if (!clubExists)
        {
            return (null, false);
        }

        var enrollments = await dbContext.Enrollments
            .Where(e => e.ClubId == clubId)
            .OrderByDescending(e => e.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

        return (mapper.Map<List<EnrollmentDto>>(enrollments), true);
    }
    
    public async Task<(bool Found, bool Forbidden)> DeleteOwnAsync(int enrollmentId, string userId)
    {
        var enrollment = await dbContext.Enrollments.FirstOrDefaultAsync(e => e.Id == enrollmentId);
        if (enrollment == null)
        {
            return (false, false);
        }

        if (enrollment.UserId != userId)
        {
            return (true, true);
        }

        dbContext.Enrollments.Remove(enrollment);
        await dbContext.SaveChangesAsync();
        return (true, false);
    }
}