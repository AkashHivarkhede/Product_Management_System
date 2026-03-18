using Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _22_Feb_2026.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryServices _categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }


        [AllowAnonymous]
        public IActionResult Index(string search, int pageNumber = 1, int pageSize = 8)
        {
            List<Category> categories = _categoryServices.GetAllCategories(search, pageNumber, pageSize, out int totalPages).ToList();


            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(categories);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {

                if (category.ImageFile != null)
                {
                    //string uniqueFileName = Guid.NewGuid().ToString() + "_" + category.ImageFile.FileName;
                    string fileName = Path.GetFileName(category.ImageFile.FileName);
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/categories");
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        category.ImageFile.CopyTo(fileStream);
                    }
                    category.ImagePath = "~/images/categories/" + fileName; // save relative path to database
                }

                _categoryServices.AddCategory(category);
                return RedirectToAction("Index");
            }
            return View(category);

        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Edit(int id)
        {
            Category category = _categoryServices.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                if (category.ImageFile != null)
                {
                    string fileName = Path.GetFileName(category.ImageFile.FileName);
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/categories");
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        category.ImageFile.CopyTo(fileStream);
                    }
                    category.ImagePath = "~/images/categories/" + fileName; // save relative path to database
                }
                _categoryServices.UpdateCategory(category);
                return RedirectToAction("Index");
            }
            return View(category);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _categoryServices.DeleteCategory(id);
            return RedirectToAction("Index");

        }
    }
}
