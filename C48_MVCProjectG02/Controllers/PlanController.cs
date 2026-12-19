using C48_MVCProjectG02.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace C48_MVCProjectG02.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbContext = new();

        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.AsNoTracking().ToListAsync();
            return View(plans);
        }
    }
}
