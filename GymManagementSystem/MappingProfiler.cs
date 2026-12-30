using AutoMapper;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViweModels.Member;
#region MappingProfiler

//namespace GymManagementSystem
//{
//    public class MappingProfiler : Profile
//    {
//        public MappingProfiler()
//        {
//            MapMember();
//        }

//        private void MapMember()
//        {
//            CreateMap<Member, MemberViewModel>()
//                .ForMember(dest => dest.Gender, opt =>
//                    opt.MapFrom(src => src.Gender.ToString()));

//            CreateMap<Member, MemberDetailsViewModels>()

//                .ForMember(dest => dest.Address, opt =>
//                    opt.MapFrom(src =>
//                        $"{src.Address.BuildingNumber}-{src.Address.Country}-{src.Address.City}"))

//                .ForMember(dest => dest.PlanName, opt =>
//                    opt.MapFrom(src =>
//                        src.MemberShipSubscriptions
//                        .Select(ms => ms.Plan.Name)
//                        .FirstOrDefault()))

//                .ForMember(dest => dest.MembershipStartDate, opt =>
//                    opt.MapFrom(src =>
//                        src.MemberShipSubscriptions.Any()
//                        ? src.MemberShipSubscriptions.First().StartDate.ToShortDateString()
//                        : null))

//                .ForMember(dest => dest.MembershipEndDate, opt =>
//                    opt.MapFrom(src =>
//                        src.MemberShipSubscriptions.Any()
//                        ? src.MemberShipSubscriptions.First().EndDate.ToShortDateString()
//                        : null))

//                .ForMember(dest => dest.MembershipStatus, opt =>
//                    opt.Ignore());

//            CreateMap<CreatMemberViewModel, Member>
//            ().ForMember(dest => dest.Address,
//            option => option.MapFrom(src => new Address
//            {

//                City = src.City,
//                Country = src.Street,
//                BuildingNumber = src.BuildingNumber

//            }));



//        }
//    }
//}
#endregion
