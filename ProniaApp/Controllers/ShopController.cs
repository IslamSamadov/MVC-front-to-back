using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaApp.DAL;
using ProniaApp.Models;
using ProniaApp.ViewModels;

namespace ProniaApp.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;
        public ShopController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail(int id)
        {
            if(id==null || id<1)
            {
                return BadRequest();
            }
            Product products = _context.Products.Include(p=>p.Category).Include(p=>p.ProductImages).FirstOrDefault(product => product.Id == id);
            if(products==null)
            {
                return NotFound();
            }
            List<Product> relatedProducts = _context.Products
                .Where(p => p.CategoryId == products.CategoryId && p.Id!= id)
                .ToList();
            DetailVM detailVM = new DetailVM
            {
                Products = products,
                RelatedProducts = relatedProducts
            };
            return View(detailVM);
        }
    }
}
