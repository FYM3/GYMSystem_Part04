using GYMSystem_Part04.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem_Part04.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            this._memberService = memberService;
        }

        #region Get All Members

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);

            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                
                return RedirectToAction("Index");
            }

            return View(memberDetails);
        }

        #endregion

    }
}
