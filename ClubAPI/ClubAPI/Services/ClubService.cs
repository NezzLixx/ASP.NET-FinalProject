using AutoMapper;
using ClubAPI.Data;
using ClubAPI.Models;
using ClubAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace ClubAPI.Services;

public class ClubService(ClubsDbContext dbContext, IMapper mapper)
{
    public async Task<PageResult<ClubDto>> GetPagedAsync(PageRequest<ClubFilter> request)
    {
        var query = dbContext.Clubs
            .Include(c => c.Enrollments)
            .AsNoTracking()
            .AsQueryable();

        var filter = request.Filter;
        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                var cat = filter.Category.Trim();
                query = query.Where(c => c.Category == cat);
            }

            if (filter.Day.HasValue)
            {
                query = query.Where(c => c.DayOfWeek == filter.Day.Value);
            }

            if (filter.OnlyFree == true)
            {
                query = query.Where(c => c.Enrollments.Count < c.Capacity);
            }
        }

        var totalItems = await query.CountAsync();

        var clubs = await query
            .OrderBy(c => c.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)request.PageSize);

        return new PageResult<ClubDto>
        {
            TotalItems = totalItems,
            TotalPages = totalPages,
            CurrentPage = request.Page,
            PageSize = request.PageSize,
            Items = mapper.Map<List<ClubDto>>(clubs)
        };
    }

    public async Task<ClubDto?> GetByIdAsync(int id)
    {
        var club = await dbContext.Clubs
            .Include(c => c.Enrollments)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (club == null)
        {
            return null;
        }

        return mapper.Map<ClubDto>(club);
    }

    public async Task<ClubDto> CreateAsync(CreateUpdateClubDto dto)
    {
        var club = mapper.Map<Club>(dto);

        dbContext.Clubs.Add(club);
        await dbContext.SaveChangesAsync();

        return mapper.Map<ClubDto>(club);
    }

    public async Task<(bool Found, bool CapacityConflict)> UpdateAsync(int id, CreateUpdateClubDto dto)
    {
        var club = await dbContext.Clubs
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (club == null)
        {
            return (false, false);
        }

        if (dto.Capacity < club.Enrollments.Count)
        {
            return (true, true);
        }

        mapper.Map(dto, club);
        await dbContext.SaveChangesAsync();

        return (true, false);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var club = await dbContext.Clubs.FirstOrDefaultAsync(c => c.Id == id);
        if (club == null)
        {
            return false;
        }

        dbContext.Clubs.Remove(club);
        await dbContext.SaveChangesAsync();

        return true;
    }
    
    public async Task<List<ClubDto>> GetPopularAsync(int count = 3)
    {
        var popularClubs = await dbContext.Clubs
            .Include(c => c.Enrollments)
            .AsNoTracking()
            .OrderByDescending(c => c.Enrollments.Count)
            .ThenBy(c => c.Id)
            .Take(count)
            .ToListAsync();

        return mapper.Map<List<ClubDto>>(popularClubs);
    }
}