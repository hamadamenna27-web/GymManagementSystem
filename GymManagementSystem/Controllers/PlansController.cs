using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
#region PlansController

//namespace GymManagementSystem.Controllers
//{
//    public class PlansController : Controller
//    {
//        //viewbag view data

//        //=send extra data between controller and view

//        // both use same strong
//        //both are available in curren http request++/++


//        //view =>layout

//        //view =>partial view
//        //view data =>object casting 
//        //view bad gynamic=>no exlict casting

//        //tempdata
//        //=>send extra data between different ttp request
//        //survive agai radirrct

//        //tempdata[Key]="valu"
//        private readonly IPlanRepositroy _PlanRepository;
//        private readonly IMemberShipRepoistory _memberShipRepoistory;

//        public PlansController(IPlanRepositroy PlanRepository, IMemberShipRepoistory memberShipRepoistory)
//        {
//            _PlanRepository = PlanRepository;
//            _memberShipRepoistory = memberShipRepoistory;

//        }


//        public async Task<IActionResult> Index(CancellationToken ct)
//        {
//            var Plans = await _PlanRepository.GetAllAsync(ct);
//            return View(Plans);
//        }
//        [HttpGet]
//        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
//        {
//            var plan = await _PlanRepository.GetByIdAsync(id, cancellationToken);
//            if(plan is null || !plan.IsActive)
//            {
//                TempData["ErrorMessag"] = "this plan cant be edit";

//              return RedirectToAction(nameof(Index));
//            }
//            var hasCurrentMembershipAsync = await _memberShipRepoistory.AnyAsync(m=>m.PlanId==id&&m.EndDate>DateTime.Now, cancellationToken);
//            if (hasCurrentMembershipAsync)
//            {
//                TempData["ErrorMessag"] = "this plan cant be edit";

//                return RedirectToAction(nameof(Index));

//            }
//            return View(plan);
//        }


//    }
//}

#endregion
