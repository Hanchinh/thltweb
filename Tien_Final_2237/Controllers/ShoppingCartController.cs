using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tien_Final_2237.Data;
using Tien_Final_2237.Models;

namespace Tien_Final_2237.Controllers
{
    [Authorize] // Bắt buộc đăng nhập mới được xài giỏ hàng
    public class ShoppingCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShoppingCartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            // Lấy giỏ hàng từ Database
            var dbItems = await _context.CartDbItems.Where(c => c.UserId == user.Id).ToListAsync();

            // Đóng gói lại thành ShoppingCart để giao diện (View) không bị lỗi
            var cart = new ShoppingCart();
            foreach (var dbItem in dbItems)
            {
                var product = await _context.Products.FindAsync(dbItem.ProductId);
                if (product != null)
                {
                    cart.Items.Add(new CartItem
                    {
                        ProductId = product.Id,
                        Name = product.Name,
                        Price = product.Price,
                        ImageUrl = product.ImageUrl,
                        Quantity = dbItem.Quantity
                    });
                }
            }
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            var existingItem = await _context.CartDbItems.FirstOrDefaultAsync(c => c.UserId == user.Id && c.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _context.CartDbItems.Add(new CartDbItem { UserId = user.Id, ProductId = productId, Quantity = quantity });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var user = await _userManager.GetUserAsync(User);
            var existingItem = await _context.CartDbItems.FirstOrDefaultAsync(c => c.UserId == user.Id && c.ProductId == productId);

            if (existingItem != null)
            {
                if (quantity > 0) existingItem.Quantity = quantity;
                else _context.CartDbItems.Remove(existingItem);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            var existingItem = await _context.CartDbItems.FirstOrDefaultAsync(c => c.UserId == user.Id && c.ProductId == productId);

            if (existingItem != null)
            {
                _context.CartDbItems.Remove(existingItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            var hasItems = await _context.CartDbItems.AnyAsync(c => c.UserId == user.Id);
            if (!hasItems) return RedirectToAction("Index");
            return View(new Order());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            var user = await _userManager.GetUserAsync(User);
            var dbItems = await _context.CartDbItems.Where(c => c.UserId == user.Id).ToListAsync();
            if (!dbItems.Any()) return RedirectToAction("Index");

            order.UserId = user.Id;
            order.OrderDate = DateTime.UtcNow;

            decimal total = 0;
            order.OrderDetails = new List<OrderDetail>();

            foreach (var dbItem in dbItems)
            {
                var product = await _context.Products.FindAsync(dbItem.ProductId);
                if (product != null)
                {
                    total += product.Price * dbItem.Quantity;
                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = dbItem.ProductId,
                        Quantity = dbItem.Quantity,
                        Price = product.Price
                    });
                }
            }

            order.TotalPrice = total;
            _context.Orders.Add(order);

            // Thanh toán xong thì xóa giỏ hàng trong Database
            _context.CartDbItems.RemoveRange(dbItems);
            await _context.SaveChangesAsync();

            return View("OrderCompleted", order.Id);
        }
    }
}