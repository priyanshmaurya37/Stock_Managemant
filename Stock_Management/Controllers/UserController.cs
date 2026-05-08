using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock_Management.Models;
using System.Security.Claims;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Stock_Management.Controllers
{
    public class UserController : Controller
    {
        DatabaseConnection con;
        public UserController(DatabaseConnection con)
        {
            this.con = con; 
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult User_Registration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult User_Registration(User_Reg data)
        {
            if (!ModelState.IsValid)
    {
        return View(data);
    }
            var userExists = con.User_Reg.FirstOrDefault(x => x.User_Name == data.User_Name && x.Password == data.Password);
            if (userExists != null)
            {
                TempData["Error"] = "Username already exists!";
                return View(data);
            }

            var emailExists = con.User_Reg.FirstOrDefault(x => x.Email == data.Email);
            if (emailExists != null)
            {
                TempData["Error"] = "Email already registered!";
                return View(data);
            }

            var mobileExists = con.User_Reg.FirstOrDefault(x => x.User_Mobile == data.User_Mobile);
            if (mobileExists != null)
            {
                TempData["Error"] = "Mobile already registered!";
                return View(data);
            }

            con.User_Reg.Add(data);
            con.SaveChanges();
            TempData["Success"] = "Registration successful!";
            return RedirectToAction("User_Registration");
        }

        //public IActionResult User_Show()
        //{
        //    var data = con.User_Reg.ToList();
        //    return View(data);
        //}

        //public async Task<IActionResult> Search(string Keyword)
        //{
        //    if (string.IsNullOrEmpty(Keyword))
        //    {
        //        var allData = await con.User_Reg.ToListAsync();
        //        return Json(allData);
        //    }

        //    var result = await con.User_Reg.Where(x => x.User_Name.Contains(Keyword) || x.User_Mobile.Contains(Keyword)).ToListAsync();
        //    return Json(result);
        //}


        [AllowAnonymous]
        public IActionResult LoginPage()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> LoginPage(IFormCollection form)
        {
            string userName = form["User_Name"];
            string password = form["Password"];

            var data = con.User_Reg.FirstOrDefault(x => x.User_Name == userName && x.Password == password);

            if (data != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, data.User_Name),
                    new Claim("UserId", data.ID.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);


                //await HttpContext.SignInAsync(
                //    CookieAuthenticationDefaults.AuthenticationScheme,
                //    principal,
                //    new AuthenticationProperties
                //    {
                //        IsPersistent = true, // remember me
                //        ExpiresUtc = DateTime.UtcNow.AddSeconds(10)
                //    });

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                TempData["Success"] = "Login successful!";
                return RedirectToAction("Index", "Stock_Mag");
            }
            else
            {
                TempData["Error"] = "Invalid username or password!";
                return RedirectToAction("LoginPage");
            }
        }

    }

  
}
