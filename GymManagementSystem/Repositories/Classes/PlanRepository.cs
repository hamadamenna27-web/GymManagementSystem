
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities.Enums;
using System.Linq.Expressions;
#region PlanRepository

//namespace GymManagementSystem.Repositories.Classes
//{
//    public class PlanRepository : IPlanRepositroy
//    {
//        private readonly GymDbContextet _dbContext;

//        public PlanRepository(GymDbContextet dbContext)
//        {
//            _dbContext = dbContext;
//        }

//        public async Task<IEnumerable<Entities.Enums.Plan>> GetAllAsync(
//            CancellationToken ct = default)
//        {
//            return await _dbContext.Plans.ToListAsync(ct);
//        }

//        public async Task<Entities.Enums.Plan?> GetByIdAsync(
//            int id, CancellationToken ct = default)
//        {
//            return await _dbContext.Plans.FindAsync(
//                new object[] { id }, ct);
//        }

//        public Task GetPlanbyIdAsync(int id, CancellationToken cancellationToken)
//        {
//            throw new NotImplementedException();
//        }

//        //public Task GetPlanbyIdAsync(int id, CancellationToken cancellationToken)
//        //{
//        //    throw new NotImplementedException();
//        //}

//        //public Task<int> UpdateAsync(CancellationToken ct = default)
//        //{
//        //    throw new NotImplementedException();
//        //}

//        public async Task<int> UpdateAsync(CancellationToken ct = default)
//        {
//            try 
//          {

//                return await _dbContext.SaveChangesAsync(ct);

//            }        
//            catch(DbUpdateException ex)
//            {
//                Console.WriteLine(ex);
//                return 0;
//            }

//        }

//    }
//} 
#endregion
