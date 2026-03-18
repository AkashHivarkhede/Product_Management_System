using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace _22_Feb_2026.Controllers
{
    public class AccountController : Controller
    {

        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            //var user = _userService.Login(loginModel.Email, loginModel.Password);

            //if(user == null)
            //{
            //    ModelState.AddModelError(string.Empty, "Invalid email or password");
            //    return View(loginModel);
            //}

            if (ModelState.IsValid)
            {
                var user = _userService.Login(loginModel.Email, loginModel.Password);

                if(User == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password");
                    return View(loginModel);
                }


                if (!user.IsActive)
                {
                    ModelState.AddModelError("", "Your account has been blocked. Please contact to Admin");
                    return View(loginModel);
                }

                if (user != null)
                {
                    var claims = new List<Claim>()
                   {
                      new Claim(ClaimTypes.Name , user.Name),
                      new Claim(ClaimTypes.Role , user.RoleName),
                      new Claim(ClaimTypes.NameIdentifier , user.Id.ToString())
                   };

                    var identity = new ClaimsIdentity(claims, "CookieAuth");
                    var principal = new ClaimsPrincipal(identity);


                    await HttpContext.SignInAsync("CookieAuth", principal);

                    if(user.RoleName == "Admin" || user.RoleName == "Manager")
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password");
                    return View(loginModel);
                }
            }

            return View(loginModel);
        }

        [HttpGet]

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            _userService.Register(user);
            if (user == null) {
                ModelState.AddModelError(string.Empty, "Invalid registration details");
                return View(user);
            }
            return RedirectToAction("Login");

        }
    }
}
