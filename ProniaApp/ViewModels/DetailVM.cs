using Microsoft.AspNetCore.Mvc;
using ProniaApp.Models;

namespace ProniaApp.ViewModels
{
    public class DetailVM
    {
        public Product Products { get; set; }
        public List<Product> RelatedProducts { get; set; }
    }
}
