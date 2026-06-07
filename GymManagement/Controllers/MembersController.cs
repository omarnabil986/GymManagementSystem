using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // Get BaseUrl/Members/Index
        // Index - List all members

        public async Task<IActionResult> Index(CancellationToken ct) 
        { 
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }


        // Get BaseUrl/Members/MemberDetails/{id}
        // MemberDetails - show one member's details


        // Get BaseUrl/Members/HealthRecordDetails/{id}
        // HealthRecordDetails - show one member's health record details

        #region Create Member

        // Get BaseUrl/Members/Create
        // Create - show empty form
        [HttpGet]
        public IActionResult Create() => View();


        // Post BaseUrl/Members/Create {Member}
        // CreateMember - submit form
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(nameof(Create),model);

           var result = await _memberService.CreateMemberAsync(model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Create Member";

            return RedirectToAction(nameof(Index));
        }

        #endregion


    }
}
