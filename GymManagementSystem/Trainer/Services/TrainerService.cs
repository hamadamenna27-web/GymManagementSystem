using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Trainer;
#region TrainerService

//namespace GymManagementSystem.Services.Implementation
//{
//    public class TrainerService : ITrainerService
//    {
//        private readonly ITrainerRepository _trainerRepository;

//        public TrainerService(ITrainerRepository trainerRepository)
//        {
//            _trainerRepository = trainerRepository;
//        }

//        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(
//            CancellationToken ct = default)
//        {
//            return await _trainerRepository.GetAllAsync(ct);
//        }

//        public async Task<bool> CreateTrainerAsync(
//            TrainerViewModel model,
//            CancellationToken ct = default)
//        {
//            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
//            {
//                return false;
//            }

//            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
//            {
//                return false;
//            }

//            var trainer = new Trainer
//            {
//                Name = model.Name,
//                Email = model.Email,
//                Phone = model.Phone,
//                DateofBirth = model.DateofBirth,
//                Address = model.Address,
//                Gender = model.Gender,
//                HireDate = model.HireDate,
//                Specilaties = model.Specilaties
//            };

//            return await _trainerRepository.AddAsync(trainer, ct) > 0;
//        }

//        public async Task<bool> UpdateTrainerAsync(
//            TrainerViewModel model,
//            CancellationToken ct = default)
//        {
//            var trainer = await _trainerRepository.FirstOrDefaultAsync(
//                t => t.Id == model.Id,
//                tracking: true,
//                cancellationToken: ct);

//            if (trainer is null)
//                return false;

//            if (await _trainerRepository.AnyAsync(
//                t => t.Email == model.Email && t.Id != model.Id, ct))
//            {
//                return false;
//            }

//            if (await _trainerRepository.AnyAsync(
//                t => t.Phone == model.Phone && t.Id != model.Id, ct))
//            {
//                return false;
//            }

//            trainer.Name = model.Name;
//            trainer.Email = model.Email;
//            trainer.Phone = model.Phone;
//            trainer.DateofBirth = model.DateofBirth;
//            trainer.Address = model.Address;
//            trainer.Gender = model.Gender;
//            trainer.HireDate = model.HireDate;
//            trainer.Specilaties = model.Specilaties;

//            return await _trainerRepository.UpdateAsync(trainer, ct) > 0;
//        }

//        public async Task<bool> DeleteTrainerAsync(
//            int id,
//            CancellationToken ct = default)
//        {
//            var trainer = await _trainerRepository.FirstOrDefaultAsync(
//                t => t.Id == id,
//                tracking: true,
//                cancellationToken: ct);

//            if (trainer is null)
//                return false;

//            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
//        }

//        public async Task<TrainerViewModel?> GetByIdAsync(
//            int id,
//            CancellationToken ct = default)
//        {
//            var trainer = await _trainerRepository.FirstOrDefaultAsync(
//                t => t.Id == id,
//                cancellationToken: ct);

//            if (trainer is null)
//                return null;

//            return new TrainerViewModel
//            {
//                Id = trainer.Id,
//                Name = trainer.Name,
//                Email = trainer.Email,
//                Phone = trainer.Phone,
//                DateofBirth = trainer.DateofBirth,
//                Address = trainer.Address,
//                Gender = trainer.Gender,
//                HireDate = trainer.HireDate,
//                Specilaties = trainer.Specilaties
//            };
//        }
//    }
//}
#endregion
