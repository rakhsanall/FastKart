using FastKartAuth.Contexts;
using FastKartAuth.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastKartAuth.Controllers
{
    public class AccountController(AppDbContext _context,SignInManager<AppUser> _signinManager, UserManager<AppUser> _userManager) : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            AppUser user = new()
            {
                FullName = model.FullName,
                UserName=model.Username,
                Email=model.Email
            };
           
            var result=await _userManager.CreateAsync(user, model.Password);

            if(!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            return View();
            }
            return Ok("ok");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user =await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(model);
            }
            bool isloginned = await _userManager.CheckPasswordAsync(user, model.Password);
            if (isloginned==false)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(model);
            }
            await _signinManager.SignInAsync(user,false);
            return Ok("login oldu");

        }
    }
}
