using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Basis.Data;
using Basis.Models;

namespace Basis.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Shop
        public async Task<IActionResult> Index()
        {
            var items = await _context.ShopItems.ToListAsync();
            return View(items);
        }

        // POST: /Shop/Buy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(int itemId)
        {
            var user = await _context.Users
                .Include(u => u.Stats)
                .FirstOrDefaultAsync(u => u.Id == 1);

            if (user == null || user.Stats == null)
                return NotFound();

            var item = await _context.ShopItems
                .FirstOrDefaultAsync(i => i.Id == itemId);

            if (item == null)
                return NotFound();

            if (user.Stats.Coins < item.Price)
            {
                TempData["Error"] = "Недостаточно монет.";
                return RedirectToAction("Index");
            }

            user.Stats.Coins -= item.Price;

            user.Stats.CurrentHearts = user.Stats.MaxHearts;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Жизни полностью восстановлены!";
            return RedirectToAction("Index");
        }
    }
}
