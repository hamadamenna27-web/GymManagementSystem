
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Member;
using Microsoft.AspNetCore.Mvc;
#region MemberController

//namespace GymManagementSystem.Configurations
//{
//    public class MemberController : Controller
//    {
//        private readonly IMemberService _memberService;

//        public MemberController(IMemberService memberService)
//        {
//            _memberService = memberService;
//        }

//        public async Task<IActionResult> Index(CancellationToken ct)
//        {
//            var member = await _memberService.GetAllMembersAsync(ct);

//            return View(member);
//        }

//        [HttpGet]
//        public async Task<IActionResult> Details(int id, CancellationToken ct)
//        {
//            var memberViewModel = await _memberService.GetMemberDetall(id, ct);

//            if (memberViewModel is null)
//            {
//                TempData["ErrorMessage"] = "Member NOT Found";
//                return RedirectToAction(nameof(Index));
//            }

//            return View(memberViewModel);
//        }

//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            CreatMemberViewModel model,
//            CancellationToken ct)
//        {
//            if (!ModelState.IsValid)
//                return View(model);

//            var res = await _memberService.CreateMemberAsync(model, ct);

//            if (res == false)
//            {
//                ModelState.AddModelError("", "A member can't be created");
//                return View(model);
//            }

//            TempData["SuccessMessage"] = "Member Created";

//            return RedirectToAction(nameof(Index));
//        }

//        [HttpGet]
//        public async Task<IActionResult>Edit(int id,CancellationToken ct)
//        {
//            var member = await _memberService.GetMemberToUpdate(id, ct);
//            if(member is null)
//            {

//                TempData["ErrorMessage"] = "Member not  founf";

//                return RedirectToAction(nameof(Index));
//            }
//            return View(member);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model, CancellationToken ct)
//        {
//            if (!ModelState.IsValid)
//                return View(model);
//            var res = await _memberService.UpdateMemberAsync(id, model, ct);
//            if (!res)
//            {

//                ModelState.AddModelError("", "Member Update Successfully");
//                return View(model);
//            }

//            TempData["SuccessMessage"] = "Member Created";

//            return RedirectToAction(nameof(Index));
//        }


//    }
//}
#endregion
