using Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _22_Feb_2026.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {

        private readonly IUserService _userService;
        private readonly ApplicationDbContext _UserRole;
        public AdminUserController(IUserService userService , ApplicationDbContext userRole)
        {
            _userService = userService;
            _UserRole = userRole;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var users = _userService.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.Roles = _UserRole.Roles.ToList();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string roleName)
        {
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            _userService.UpdateUserRole(id, roleName);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            _userService.ToggleUserStatus(id);
            return RedirectToAction("Index");

        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            _userService.Delete(id);
            return RedirectToAction("Index");
        }
     }
}
