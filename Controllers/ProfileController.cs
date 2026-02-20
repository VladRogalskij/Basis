using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Basis.Data;

namespace Basis.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _context.Users
                .Include(u => u.Stats)
                .Include(u => u.Results)
                .ThenInclude(r => r.Question)
                .FirstOrDefaultAsync(u => u.Id == 1);

            if (user == null)
                return NotFound();

            return View(user);
        }
    }
}
