
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels;
using GymManagementSystem.ViweModels.Member;
#region PlanServics

//namespace GymManagementSystem.Services.Implementation
//{
//    public class PlanServics : IPlanService
//    {
//        private readonly IMemberShipRepoistory _memberShipRepoistory;
//        private readonly IPlanRepositroy _planRepositroy;

//        public PlanServics(
//            IPlanRepositroy planRepositroy,
//            IMemberShipRepoistory memberShipRepoistory)
//        {
//            _memberShipRepoistory = memberShipRepoistory;
//            _planRepositroy = planRepositroy;
//        }

//        public async Task<IEnumerable<PlanViweModels>> GetAllPlanAsync(
//            CancellationToken cancellationToken = default)
//        {
//            var Plans = await _planRepositroy.GetAllAsync(cancellationToken);

//            var PlanViweModels = Plans.Select(p => new PlanViweModels()
//            {
//                Id = p.Id,
//                price = p.price,
//                Description = p.Description,
//                DurationDays = p.DurationDays,
//                IsActive = p.IsActive,
//                Name = p.Name

//            }).OrderBy(p => p.DurationDays);

//            return PlanViweModels;
//        }

//        public async Task<UpdatePlanViweModel?> GetPlanToUpdate(
//            int planId,
//            CancellationToken cancellationToken = default)
//        {
//            var plan = await _planRepositroy.GetByIdAsync(
//                planId, cancellationToken);

//            if (plan is null || !plan.IsActive)
//            {
//                return null;
//            }

//            var hasCurrentMembershipAsync =
//                await _memberShipRepoistory.AnyAsync(
//                    m => m.PlanId == planId && m.EndDate > DateTime.Now,
//                    cancellationToken);

//            if (hasCurrentMembershipAsync)
//            {
//                return null;
//            }

//            var PlanViweModels = new UpdatePlanViweModel()
//            {
//                PlanName = plan.Name,
//                Description = plan.Description,
//                DurationDays = plan.DurationDays,
//                price = plan.price
//            };

//            return PlanViweModels;
//        }

//        public async Task<bool> ToggleActivationAsync(
//            int planId,
//            CancellationToken cancellationToken = default)
//        {
//            var plan = await _planRepositroy.GetByIdAsync(
//                planId, cancellationToken);

//            if (plan is null)
//            {
//                return false;
//            }

//            var hasCurrentMembershipAsync =
//                await _memberShipRepoistory.AnyAsync(
//                    m => m.PlanId == planId &&
//                         m.EndDate > DateTime.Now,
//                    cancellationToken);

//            if (plan.IsActive && hasCurrentMembershipAsync)
//            {
//                return false;
//            }

//            plan.IsActive = !plan.IsActive;
//            plan.UpdatedAt = DateTime.Now;

//            return await _planRepositroy.UpdateAsync(
//                cancellationToken) > 0;
//        }

//        public async Task<bool> UpdatePlanAsync(
//            int id,
//            UpdatePlanViweModel model,
//            CancellationToken cancellationToken = default)
//        {
//            var plan = await _planRepositroy.GetByIdAsync(
//                id, cancellationToken);

//            if (plan is null || !plan.IsActive)
//            {
//                return false;
//            }

//            plan.Name = model.PlanName;
//            plan.Description = model.Description;
//            plan.DurationDays = model.DurationDays;
//            plan.price = model.price;

//            plan.UpdatedAt = DateTime.Now;

//            return await _planRepositroy.UpdateAsync(
//                cancellationToken) > 0;
//        }
//    }
//}
#endregion
