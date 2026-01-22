using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaApp.DAL;
using ProniaApp.Models;
using ProniaApp.ViewModels;

namespace ProniaApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            
            /*List<Slide> slides = new List<Slide>()
            {
                    new Slide
                    {
                        Title = "New Plant1",
                        Description = "On all products",
                        Discount = 50,
                        Image = "2-1-960x741.jpg",
                        Order = 3
                    },
                    new Slide
                    {
                        Title = "New Plant2",
                        Description = "On selected items",
                        Discount = 30,
                        Image = "1-1-524x617.png",
                        Order = 1
                    },
                    new Slide
                    {
                        Title = "New Plant3",
                        Description = "On new arrivals",
                        Discount = 20,
                        Image = "1-2-524x617.png",
                        Order = 2
                    }
            };
            _context.Slides.AddRange(slides);
            _context.SaveChanges();*/
            HomeVM homeVM = new HomeVM
            {
                Slides =await _context.Slides.OrderBy(s => s.Order).ToListAsync(),
                Products =await _context.Products.Include(p=>p.ProductImages).ToListAsync()
            };
            return View(homeVM);
        }
    }
}
