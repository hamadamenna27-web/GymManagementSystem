
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Member;
#region MemberService

//namespace GymManagementSystem.Services.Implementation
//{
//    public class MemberService : IMemberService
//    {
//        private readonly IMemberRepository _memberRepository;

//        public MemberService(IMemberRepository memberRepository)
//        {
//            _memberRepository = memberRepository;
//        }

//        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
//        {
//            var members = await _memberRepository.GetAllAsync(ct);

//            return members.Select(m => new MemberViewModel()
//            {
//                Id = m.Id,
//                Email = m.Email,
//                Name = m.Name,
//                phone = m.phone,
//                Gender = m.Gender.ToString()
//            });
//        }

//        public async Task<MemberDetailsViewModels?> GetMemberDetail(
//            int id,
//            CancellationToken cancellationToken)
//        {
//            var member = await _memberRepository
//                .GetMemberWithCurrentOrUpcomingMembership(
//                    id,
//                    DateTime.Now,
//                    cancellationToken);

//            if (member is null)
//            {
//                return null;
//            }

//            var subscription = member.MemberShipSubscriptions
//                .FirstOrDefault();

//            return new MemberDetailsViewModels
//            {
//                Id = member.Id,
//                Name = member.Name,
//                Email = member.Email,
//                Phone = member.Phone,
//                Gender = member.Gender.ToString(),
//                Dob = member.DateOfBirth.ToString(),

//                Address = $"{member.Address.BuildingNumber} - {member.Address} - {member.Address.City}",

//                PlanName = subscription?.Plan?.Name,

//                MembershipStartDate = subscription?.StartDate.ToShortDateString(),

//                MembershipEndDate = subscription?.EndDate.ToShortDateString(),

//                MembershipStatus = subscription is null
//                    ? null
//                    : subscription.StartDate <= DateTime.Now
//                        ? "Active"
//                        : "UpComing"
//            };
//        }
//    }
//}
#endregion
