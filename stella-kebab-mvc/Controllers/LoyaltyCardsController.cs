using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using stella_kebab_mvc.Data;
using stella_kebab_mvc.Models;

namespace stella_kebab_mvc.Controllers
{
    public class LoyaltyCardsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoyaltyCardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض كل الكروت
        public async Task<IActionResult> Index()
        {
            var loyaltyCards = await _context.LoyaltyCards
                .Include(l => l.User)
                .ToListAsync();

            return View(loyaltyCards);
        }

        // تفاصيل كارت
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var loyaltyCard = await _context.LoyaltyCards
                .Include(l => l.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (loyaltyCard == null) return NotFound();

            return View(loyaltyCard);
        }

        // إنشاء كارت جديد
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoyaltyCard loyaltyCard)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loyaltyCard);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName", loyaltyCard.UserId);
            return View(loyaltyCard);
        }

        // تعديل كارت
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loyaltyCard = await _context.LoyaltyCards.FindAsync(id);
            if (loyaltyCard == null) return NotFound();

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName", loyaltyCard.UserId);
            return View(loyaltyCard);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LoyaltyCard loyaltyCard)
        {
            if (id != loyaltyCard.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loyaltyCard);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoyaltyCardExists(loyaltyCard.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName", loyaltyCard.UserId);
            return View(loyaltyCard);
        }

        // حذف كارت
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loyaltyCard = await _context.LoyaltyCards
                .Include(l => l.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (loyaltyCard == null) return NotFound();

            return View(loyaltyCard);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loyaltyCard = await _context.LoyaltyCards.FindAsync(id);
            if (loyaltyCard != null)
            {
                _context.LoyaltyCards.Remove(loyaltyCard);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LoyaltyCardExists(int id)
        {
            return _context.LoyaltyCards.Any(e => e.Id == id);
        }
    }
}
