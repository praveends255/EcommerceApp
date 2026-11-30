using Microsoft.AspNetCore.Mvc;
using EcommerceApp.Data;
using EcommerceApp.Models;
using EcommerceApp.Models.ViewModels;
namespace EcommerceApp.Controllers
{
    public class StoreController : Controller
    {

        private readonly AppDbContext _context;

        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IQueryable<Product> products = _context.Products;

            products = products.OrderByDescending(p => p.CreatedAt).Take(12);
            var result = products.ToList();
            return View(result);
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var product = _context.Products.Find(id);

            if(product==null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult AllProducts(int page = 1)
        {
            int pageSize = 12;

            var totalProducts = _context.Products.Count();

            var products = _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new ProductListViewModel
            {
                Products = products,
                PageNumber = page,
                PageSize = pageSize,
                TotalProducts = totalProducts,
                TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize)
            };

            return View(model);
        }
    }
}
