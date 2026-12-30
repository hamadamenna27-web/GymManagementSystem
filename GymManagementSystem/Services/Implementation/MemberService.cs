
using AutoMapper;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Member;
using System.Collections;
#region MemberService

//namespace GymManagementSystem.Services.Implementation
//{
//    public class MemberService : IMemberService
//    {
//        private readonly IMemberRepository _memberRepository;
//        private readonly IMapper _mapper;

//        public MemberService(IMemberRepository memberRepository, IMapper mapper)
//        {
//            _memberRepository = memberRepository;
//            _mapper = mapper;
//        }

//        public async Task<bool> CreateMemberAsync(CreatMemberViewModel model, CancellationToken ct)
//        {
//            if (await _memberRepository.AnyAsync(M => M.Email == model.Email))
//            {
//                return false;
//            }

//            if (await _memberRepository.AnyAsync(M => M.Phone == model.Phone))
//            {
//                return false;
//            }
//            var member = _mapper.Map<Member>(model);
//           var res= await _memberRepository.AddAsync(member , ct);
//            return res > 0;
//        }

//        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
//        {
//            var members = await _memberRepository.GetAllAsync(ct);

//            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>((IEnumerable<Member>)members);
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
//            var vieModel = _mapper.Map<MemberDetailsViewModels>(member);
//            var subscription = member.MemberShipSubscriptions.FirstOrDefault();
          
//             if(subscription is not null)
//            {
//                vieModel.MembershipStatus = subscription.StartDate <= DateTime.Now ? "Active" : "UpComing";
//            }

//            return vieModel;
//        }

//        public Task<MemberDetailsViewModels> GetMemberDetall(int id, CancellationToken cancellationToken = default)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int memberId, CancellationToken cancellationToken = default)
//        {
//            var member = await _memberRepository.FirstOrDefaultAsync
//                (m => m.Id == memberId, cancellationToken: cancellationToken);
//            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
//        }

//        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct)
//        {
//            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, cancellationToken:ct);
//            if (member is null) return false;
//            if (await _memberRepository.AnyAsync(M => M.Email == model.Email&&M.Id!=id,ct))
//            {
//                return false;
//            }

//            if (await _memberRepository.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct))
//            {
//                return false;
//            }
//               _mapper.Map<UpdateMemberViewModel ,Member>(model,member);
//            return await _memberRepository.UpdateAsync(ct)>0;
//        }
//    }
//}
#endregion
