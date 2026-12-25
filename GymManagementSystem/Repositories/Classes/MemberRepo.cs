
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Implementation;
using GymManagementSystem.ViweModels.Member;
using Microsoft.EntityFrameworkCore;
#region MemberRepo

//namespace GymManagementSystem.Repositories.Classes
//{
//    public class MemberRepo : IMemberRepository
//    {
//        private readonly GymDbContextet _DbContextet;

//        public MemberRepo(GymDbContextet dbContextet)
//        {
//            _DbContextet = dbContextet;
//        }

//        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(
//            CancellationToken ct = default)
//        {
//            return await _DbContextet.Members
//                .AsNoTracking()
//                .Select(m => new MemberViewModel
//                {
//                })
//                .ToListAsync(ct);
//        }

//        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembership(int id, DateTime now, CancellationToken ct = default)
//        {
//            return await _DbContextet.Members.AsNoTracking()
//                .Include(m => m.MemberShipSubscriptions.Where(ms => ms.EndDate > now).OrderBy(ms => ms.StartDate)
//                .Take(1))
//                .ThenInclude(ms => ms.Plan).FirstOrDefaultAsync(m => m.Id == id, ct);

//        }
//    }
//}
#endregion
