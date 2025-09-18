using AutoMapper;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Region, RegionDTO>().ReverseMap();
            CreateMap<AddRegionRequestDTO, Region>().ReverseMap();
            CreateMap<UpdateRegionRequestDTO, Region>().ReverseMap();

            CreateMap<AddWalkRequestDTO, Walk>().ReverseMap();
            CreateMap<UpdateWalkRequestDTO, Walk>().ReverseMap();
            CreateMap<Walk, WalkDTO>().ReverseMap();

            CreateMap<Difficulty, DifficultyDTO>().ReverseMap();

        }
    }



    // ==============================================================================

    // ------------ Example for AutoMapper ------------
    //public class AutoMapperProfiles : Profile
    //{
    //    public AutoMapperProfiles()
    //    {
    //        //CreateMap<UserDTO, UserDomain>().ReverseMap();    // Same property name

    //        CreateMap<UserDTO, UserDomain>()
    //            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName))
    //            .ReverseMap();
    //    }
    //}


    //public class UserDTO
    //{
    //    public string FullName { get; set; }
    //}

    //public class UserDomain
    //{
    //    //public string FullName { get; set; }    // Same property name
    //    public string Name { get; set; }          // Different property name
    //}
}
