using AutoMapper;
using ClubAPI.Models;
using ClubAPI.Models.DTO;

namespace ClubAPI.Models.Mappings;

public class ClubMappingProfile : Profile
{
    public ClubMappingProfile()
    {
        CreateMap<Club, ClubDto>()
            .ForMember(
                dest => dest.AvailableSpots,
                opt => opt.MapFrom(src => Math.Max(0, src.Capacity - src.Enrollments.Count))
            );

        CreateMap<CreateUpdateClubDto, Club>();

        CreateMap<Enrollment, EnrollmentDto>();

        CreateMap<CreateEnrollmentDto, Enrollment>();
    }
}