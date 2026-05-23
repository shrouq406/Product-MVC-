using Microsoft.AspNetCore.Mvc;
using Product.Models;


namespace Product.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index(string search)
        {
            var products= Models.ProductRepository.products;
            if(!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.ProductName
                .Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
            }

            return View(products);
        }
      
        public IActionResult Details(int id)
        {
            var product = Models.ProductRepository.products
                .FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Models.Product product)
        {
            if (ModelState.IsValid)
            {
                product.Id = ProductRepository.products.Max(p => p.Id) + 1;

                ProductRepository.products.Add(product);

                return RedirectToAction("Index");
            }

            return View(product);
        }
        public IActionResult Edit(int id)
        {
            var product = Models.ProductRepository.products
                .FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Models.Product product)
        {
            var oldProduct = ProductRepository.products
                .FirstOrDefault(p => p.Id == product.Id);

            if (oldProduct == null)
            {
                return NotFound();
            }

            oldProduct.ProductName = product.ProductName;
            oldProduct.Description = product.Description;
            oldProduct.Image = product.Image;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            
            var product = Models.ProductRepository.products
                .FirstOrDefault(p => p.Id == id);

            if(product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult ConfirmDelete(int id)
        {
            var product= Models.ProductRepository.products
                .FirstOrDefault(p => p.Id == id);

            ProductRepository.products.Remove(product);

            return RedirectToAction("Index");

        }

    }
}
