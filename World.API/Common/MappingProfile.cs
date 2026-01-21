using World.API.Controllers;
using World.API.DTO.Country;
using World.API.DTO.State;
using World.API.Models;

namespace World.API.Common
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {
            //CreateMap<CreateCountryDTO,Country>();
            CreateMap<Country, CreateCountryDTO>().ReverseMap(); // Alternative way
            CreateMap<Country, CountryDTO>().ReverseMap();
            CreateMap<Country,UpdateCountryDTO>().ReverseMap();

            CreateMap<State,StateDTO>().ReverseMap();
            CreateMap<State,CreateStateDTO>().ReverseMap();
            CreateMap<State,UpdateStateDTO>().ReverseMap();
        }
    }
}
