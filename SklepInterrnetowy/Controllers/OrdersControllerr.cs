using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SklepInterrnetowy.Data;
using SklepInterrnetowy.Models;

namespace SklepInterrnetowy.Controllers
{
    [Authorize] 
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create(int? productId)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync();

            ViewBag.ProductId = new SelectList(products, "Id", "Name", productId);


            return View(new CreateOrderViewModel
            {
                ProductId = productId ?? (products.FirstOrDefault()?.Id ?? 0),
                Quantity = 1
            });
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
                ViewBag.ProductId = new SelectList(products, "Id", "Name", vm.ProductId);

                return View(vm);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == vm.ProductId);
            if (product == null)
                return NotFound("Nie znaleziono produktu.");

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                OrderItems = new List<OrderItem>()
            };

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Quantity = vm.Quantity
                
            });

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        // GET: Orders/Success/5
        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }
        // GET: Orders/My
        public async Task<IActionResult> My()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

    }

}
