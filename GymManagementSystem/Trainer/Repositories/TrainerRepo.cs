using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Services.Implementation;
using GymManagementSystem.ViweModels.Trainer;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

#region TrainerRepo

//namespace GymManagementSystem.Repositories.Classes
//{
//    public class TrainerRepo : ITrainerRepository
//    {
//        private readonly GymDbContextet _DbContextet;

//        public TrainerRepo(GymDbContextet dbContextet)
//        {
//            _DbContextet = dbContextet;
//        }

//        public Task<int> AddAsync(Trainer entity, CancellationToken ct)
//        {
//            _DbContextet.Trainers.Add(entity);
//            return _DbContextet.SaveChangesAsync(ct);
//        }

//        public async Task<bool> AnyAsync(
//            Expression<Func<Trainer, bool>> predicate,
//            CancellationToken ct = default)
//        {
//            return await _DbContextet.Trainers
//                .AsNoTracking()
//                .AnyAsync(predicate, ct);
//        }

//        public async Task<Trainer?> FirstOrDefaultAsync(
//            Expression<Func<Trainer, bool>> predicate,
//            bool tracking = false,
//            CancellationToken cancellationToken = default)
//        {
//            if (tracking)
//            {
//                return await _DbContextet.Trainers
//                    .FirstOrDefaultAsync(predicate, cancellationToken);
//            }
//            else
//            {
//                return await _DbContextet.Trainers
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(predicate, cancellationToken);
//            }
//        }

//        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(
//            CancellationToken ct = default)
//        {
//            return await _DbContextet.Trainers
//                .AsNoTracking()
//                .Select(t => new TrainerViewModel
//                {
//                    Id = t.Id,
//                    Name = t.Name,
//                    Email = t.Email,
//                    Phone = t.Phone,
//                    DateofBirth = t.DateofBirth,
//                    Address = t.Address,
//                    Gender = t.Gender,
//                    HireDate = t.HireDate,
//                    Specilaties = t.Specilaties
//                })
//                .ToListAsync(ct);
//        }

//        public async Task<int> UpdateAsync(
//            Trainer entity,
//            CancellationToken ct = default)
//        {
//            try
//            {
//                return await _DbContextet.SaveChangesAsync(ct);
//            }
//            catch (DbUpdateException ex)
//            {
//                Console.WriteLine(ex);
//                return 0;
//            }
//        }

//        public async Task<int> DeleteAsync(
//            Trainer entity,
//            CancellationToken ct = default)
//        {
//            _DbContextet.Trainers.Remove(entity);
//            return await _DbContextet.SaveChangesAsync(ct);
//        }
//    }
//}

#endregion