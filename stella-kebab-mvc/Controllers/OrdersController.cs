using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using stella_kebab_mvc.Data;
using stella_kebab_mvc.Models;

namespace stella_kebab_mvc.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .ToListAsync();

            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["MenuItems"] = new SelectList(_context.MenuItems, "Id", "Name");
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order, int[] menuItemIds, int[] quantities)
        {
            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalPrice = 0;

                for (int i = 0; i < menuItemIds.Length; i++)
                {
                    var menuItem = await _context.MenuItems.FindAsync(menuItemIds[i]);
                    if (menuItem != null)
                    {
                        var orderItem = new OrderItem
                        {
                            MenuItemId = menuItem.Id,
                            Quantity = quantities[i],
                            Price = menuItem.Price
                        };
                        order.TotalPrice += menuItem.Price * quantities[i];
                        order.OrderItems.Add(orderItem);
                    }
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", order.UserId);
            ViewData["MenuItems"] = new SelectList(_context.MenuItems, "Id", "Name");
            return View(order);
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
