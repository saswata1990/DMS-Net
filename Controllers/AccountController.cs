using DMS.WebApp.Data.Entities;
using DMS.WebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DMS.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager,UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            //Read Resource File


            ModelState.AddModelError("ERR:001", "Invalid Login");

            return View(model);
        }

        public async Task<IActionResult> CreateUser()
        {
            List<string> departments = new List<string>
            {
                "RCL","HSM-2","NPM","SSM","PM","SMS-2","SMS-1","C&IT"
            };

            List<string> roles = new List<string> { "Admin", "User" };

            ViewBag.Departments = departments;
            ViewBag.Roles = roles;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var userEmail = model.UserName.ToLower()+"@dms.com";
            if (await _userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new ApplicationUser { 
                    UserName = userEmail, 
                    Email = userEmail, 
                    EmailConfirmed = true, 
                    FirstName = model.FirstName, 
                    LastName=model.LastName,
                    MiddleName =model.MiddleName ?? "",
                    Department = model.Department,
                    EmployeeId = model.EmployeeId
                };
                var result = await _userManager.CreateAsync(user, "Welcome123!");
                if (result.Succeeded) 
                    await _userManager.AddToRoleAsync(user, model.Role);
            }
            return RedirectToAction("Index");

        }
    }
}
