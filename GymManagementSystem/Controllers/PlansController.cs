using AspNetCoreGeneratedDocument;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

#region PlansController

//namespace GymManagementSystem.Controllers
//{
//    public class PlansController : Controller
//    {
//        private readonly IPlanService _planService;

//        public PlansController(IPlanService planService )
//        {
//            _planService = planService;
//        }

//        public async Task<IActionResult> Index(CancellationToken ct)
//        {
//            var PlanViweModels = _planService.GetAllPlanAsync(ct);

//            return View(PlanViweModels);
//        }

//        [HttpGet]
//        public async Task<IActionResult> Edit(
//            int id,
//            CancellationToken cancellationToken)
//        {
//            var PlanViweModels =  await _planService.GetPlanToUpdate(id, cancellationToken);

//            if (PlanViweModels is null)
//            {
//                TempData["ErrorMessag"] = "this plan cant be edit";
//                return RedirectToAction(nameof(Index));
//            }

           
//            return View(PlanViweModels);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViweModel updatedplan, CancellationToken cancellationToken)

//        {
//            if (!ModelState.IsValid)
//                return View(updatedplan);

//            var res = await _planService.UpdatePlanAsync(id, updatedplan, cancellationToken);


//            if (res)
//            {
//                TempData["SuccessMessage"] = "plan Updated";
//                return RedirectToAction(nameof(Index));
//            }
//            else
//            {
//                ModelState.AddModelError(string.Empty, "plan failed to update");
//                return View(updatedplan);
//            }


//        }
//        public async Task<IActionResult>ToogleStatus(int id , CancellationToken cancellationToken)
//        {
//            var res = await  _planService.ToggleActivationAsync(id, cancellationToken);
//            if(res)
//            {

//                TempData["SuccessMessage"]="plan update ";
//            }else
//            {
//                TempData["ErrorMessage"] = "Felied to  update ";

//            }
//            return RedirectToAction(nameof(Index));
//        }

//    }
//}

#endregion
