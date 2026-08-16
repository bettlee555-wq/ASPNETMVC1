using ASPNETMVC.Models;
using ASPNETMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> products = await _productService.GetAllProducts();

            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await _productService.AddProduct(product);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Product? product = await _productService.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            await _productService.UpdateProduct(product);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProduct(id);

            return RedirectToAction("Index");
        }
    }
}