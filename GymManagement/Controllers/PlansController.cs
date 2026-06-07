using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        //private readonly GymDbContext dbContext;
        //private readonly IPlanRepository planRepository = new PlanRepository();
        private readonly IGenericRepository<Plan> planRepository;
        public PlansController(IGenericRepository<Plan> planRepository)
        {
            this.planRepository = planRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct: ct);
            return View(plans);
        }

   
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan =planRepository.GetByIdAsync(id, ct);
            if(plan is null)
                return RedirectToAction(nameof(Index));
            return View(plan);
        }
    }
}
