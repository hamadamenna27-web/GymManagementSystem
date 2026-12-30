
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Implementation;
using GymManagementSystem.ViweModels.Member;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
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

//        public Task<int> AddAsync(Member entity, CancellationToken ct)
//        {
//            _DbContextet.Members.Add(entity);
//            return _DbContextet.SaveChangesAsync(ct);
              
//        }

//        public  async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
//        {
//            return await _DbContextet.Members.AsNoTracking().AnyAsync(predicate, ct);
//        }

//        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken cancellationToken = default)
//        {
//            if (tracking)
//            {
//                return await _DbContextet.Members.FirstOrDefaultAsync(predicate, cancellationToken);
//            }
//            else
//            {
//                    return await _DbContextet.Members.AsNoTracking(). FirstOrDefaultAsync(predicate, cancellationToken);

//              }

//            }

        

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

//        public async Task<int> UpdateAsync(CancellationToken ct = default)
//        {
//           try
//            {
//                return await _DbContextet.SaveChangesAsync(ct);
//            }catch(DbUpdateException ex)
//            {
//                Console.WriteLine(ex);
//                return 0;
//            }
                
//        }
//    }
//}
#endregion
