using AutoMapper;
using AutoMapper.Execution;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.ViewModels;
using Member = MVC_GYM_WEB.Entities.Member;

namespace MVC_GYM_WEB.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {

            //Map By Matching Property 
            //Mapping Member GetAllAsync Index
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));



            //---------------------------------------------------------------

            //Mpping Member GetMemberDetailsWithPlanAsync

            CreateMap<Member, MemberDetailsViewModel>()
               .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
               .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(x => x.Plan.Name).FirstOrDefault()))
               .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
               .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
               .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));

            //-------------------------------------------------------------------


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {

                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City,


                }));

            //--------------------------------------------------------

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));



            //--------------------------

            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>

                {

                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;


                } );
                       
                









        }

    }

}
