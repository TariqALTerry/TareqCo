using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareqCo.Data;
using TareqCo.Models;
using TareqCo.Web.ViewModel;

namespace TareqCo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;




        public HomeController(ILogger<HomeController> logger, SignInManager<IdentityUser> signInManager, ApplicationDbContext context)
        {
            _logger = logger;
            _signInManager = signInManager;
            _context = context; 
        }

        public IActionResult ServiceWebsite()
        {
            return View();
        }  
        
        public IActionResult ServiceWebsiteDesign()
        {
            return View();
        }        
        public IActionResult ServiceVideoDesign()
        {
            return View();
        }
         public IActionResult ServiceSocialMediaAds()
        {
            return View();
        }
        
         public IActionResult ServicePrintAdDesign()
        {
            return View();
        }
        
        
         public IActionResult ServiceContent()
        {
            return View();
        }
        
        
         public IActionResult ServiceCommentary()
        {
            return View();
        } 
         public IActionResult ServiceBrandDesign()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects.ToListAsync();
            return View(projects);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LoginError = "تأكد من صحة البيانات.";
                ViewBag.ShowLoginModal = true;
                return View("Index");
            }

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "HomeAdmin");
            }

            ViewBag.LoginError = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";
            ViewBag.ShowLoginModal = true;
            return View("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
