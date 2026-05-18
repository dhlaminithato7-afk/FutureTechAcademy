using FirebaseAdmin.Auth;
using FutureTechAcademy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FutureTechAcademy.Controllers
{
    public class AccountsController : Controller
    {
        // GET: Accounts
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> SignUp(FirebaseSignup model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                if (model == null)
                    throw new Exception("Model is NULL");

                if (string.IsNullOrEmpty(model.Email))
                    throw new Exception("Email is NULL");

                if (string.IsNullOrEmpty(model.Password))
                    throw new Exception("Password is NULL");

                if (FirebaseAuth.DefaultInstance == null)
                    throw new Exception("FirebaseAuth is NULL");
                var args = new UserRecordArgs()
                {
                    Email = model.Email,
                    Password = model.Password,
                    EmailVerified = false,
                    Disabled = false
                };

                UserRecord user = await FirebaseAuth.DefaultInstance.CreateUserAsync(args);

                // ⚠️ This does NOT log the user in (important)
                Session["User"] = user.Uid;

                return RedirectToAction("Details", "Student");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(FirebaseLogin model)
        {
            var token = await FirebaseAuthService.Login(model.Email, model.Password);

            if (token == null)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            Session["Token"] = token;
            Session["User"] = model.Email;

            return RedirectToAction("Details", "Student");
        }
    }
}