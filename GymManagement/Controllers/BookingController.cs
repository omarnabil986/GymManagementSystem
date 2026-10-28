using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.BookingViewModels;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.PL.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _bookingService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForUpcommingSession(int Id, CancellationToken ct = default)
        {
            var members = await _bookingService.GetMembersForSessionAsync(Id, ct);
            return View(members);
        }
        [HttpGet]
        public async Task<IActionResult> GetMembersForOngoingSession(int Id, CancellationToken ct = default)
        {
            var members = await _bookingService.GetMembersForSessionAsync(Id, ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id, CancellationToken ct = default)
        {
            var members = await GetMembersForDropDown(id, ct);
            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.SessionId = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken ct = default)
        {
            var result = await _bookingService.CreateBookingAsync(model, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Booking created successfully." : result.error;
            return RedirectToAction(nameof(GetMembersForUpcommingSession), new { Id = model.SessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Attended(int memberId, int sessionId, CancellationToken ct = default)
        {
            var result = await _bookingService.MarkAttendedAsync(memberId, sessionId, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Attendance marked successfully." : result.error;
            return RedirectToAction(nameof(GetMembersForOngoingSession), new { Id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, int sessionId, CancellationToken ct = default)
        {
            var result = await _bookingService.CancelBookingAsync(memberId, sessionId, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Booking cancelled successfully." : result.error;
            return RedirectToAction(nameof(GetMembersForUpcommingSession), new { Id = sessionId });
        }

        private async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDown(int sessionId, CancellationToken ct = default)
        {
            var members =  await _bookingService.GetMembersForDropDownAsync(sessionId, ct);
            return members;
        }
    }
}
