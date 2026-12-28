using AutoMapper;
using C48_MVCProjectG02.Entities;
using C48_MVCProjectG02.ViewModels.Members;

namespace C48_MVCProjectG02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            // From Member To MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        }
    }
}
