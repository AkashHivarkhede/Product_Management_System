using Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _22_Feb_2026.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductServeice _productService;
        private readonly ICategoryServices _categoryServices;

        public ProductController(IProductServeice productService, ICategoryServices categoryServices)
        {
            _productService = productService;
            _categoryServices = categoryServices;
        }

        [AllowAnonymous]
        public IActionResult Index(int? CategoryId, string CategoryName, string search, int pageNumber = 1 , int pageSize = 8)
        {
           List<Product> products;

            if(CategoryId == null)
            {
                products = _productService.GetAllProducts(search,pageNumber,pageSize,out int totalPages).ToList();

                ViewBag.CurrentPage = pageNumber;
                ViewBag.TotalPages = totalPages;
                ViewBag.Search = search;

                
            }
            else
            {
                products = _productService.GetAllProducts().Where(p => p.CategoryId == CategoryId).ToList();

                ViewBag.CategoryName = CategoryName;
            }



            return View(products);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = _productService.GetProductById(id);

            ViewBag.CategoryName = _categoryServices.GetById(product.CategoryId)?.Name;

            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }


        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Create(int? CategoryId)
        {
            var product = new Product();

            if(CategoryId.HasValue)
            {
                product.CategoryId = CategoryId.Value;
            }

            ViewBag.Categories = _categoryServices.GetAllCategories().ToList();
            return View(product);
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {

            ViewBag.Categories = _categoryServices.GetAllCategories().ToList();
            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    string fileName = Path.GetFileName(product.ImageFile.FileName);
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/Products");
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        product.ImageFile.CopyTo(fileStream);
                    }
                    product.ImagePath = "~/images/Products/" + fileName; // save relative path to database
                }



                _productService.AddProduct(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                if(product.ImageFile != null)
                {
                    string fileName = Path.GetFileName(product.ImageFile.FileName);
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/Products");
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        product.ImageFile.CopyTo(fileStream);
                    }
                    product.ImagePath = "~/images/Products/" + fileName; // save relative path to database
                }
                _productService.UpdateProduct(product);
                return RedirectToAction("Index");
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
                _productService.DeleteProduct(id);
                return RedirectToAction("Index");
        }
    }
}
