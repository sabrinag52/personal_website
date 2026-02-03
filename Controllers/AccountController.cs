using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using personal_website.Models.Account;

namespace personal_website.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;


        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet("/Account")]
        public IActionResult Index(string tab = "login")
        {
            var vm = new AccountPageVm { ActiveTab = (tab == "register") ? "register" : "login" };
            return View(vm);
        }

        [HttpPost("/Account/Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind(Prefix = "Login")] LoginVm model)
        {
            var vm = new AccountPageVm
            {
                ActiveTab = "login",
                Login = model
            };

            if (!ModelState.IsValid)
                return View("Index", vm);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View("Index", vm);
            }

            var check = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: false);
            if (!check.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View("Index", vm);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");

        }


        [HttpPost("/Account/Register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind(Prefix = "Register")] RegisterVm model)
        {
            var vm = new AccountPageVm
            {
                ActiveTab = "register",
                Register = model
            };

            if (!ModelState.IsValid)
                return View("Index", vm);

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View("Index", vm);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }


        [HttpPost("/Account/Logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Index), new { tab = "login" });
        }
    }
}
