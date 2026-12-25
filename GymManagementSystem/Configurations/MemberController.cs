using GymManagementSystem.Services.Interfaces;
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
//        public  async Task <IActionResult>Index(CancellationToken ct)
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
//    }
//}
#endregion
