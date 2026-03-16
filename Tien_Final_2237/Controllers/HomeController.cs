using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Tien_Final_2237.Models;
using Tien_Final_2237.Repositories; // Thêm namespace này

namespace Tien_Final_2237.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductRepository _productRepository; // Khai báo repository

        // Inject repository vào constructor
        public HomeController(ILogger<HomeController> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách sản phẩm để hiển thị ở trang chủ
            var products = await _productRepository.GetAllAsync();

            // Trả về View cùng với danh sách sản phẩm
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}