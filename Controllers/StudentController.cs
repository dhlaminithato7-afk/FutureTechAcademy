using FutureTechAcademy.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FutureTechAcademy.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AddDetails() 
        {
            return View();
        }
        public ActionResult AddPicture() 
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> AddPicture(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("", "No file selected.");
                return View();
            }

            string extension = Path.GetExtension(file.FileName).ToLower();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Only image files are allowed.");
                return View();
            }

            if (file.ContentLength > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("", "File too large (max 5MB).");
                return View();
            }

            string userid = (string)Session["User"];

            string fileName = $"{userid}_{Guid.NewGuid()}{extension}";

            var url = await new BlobService()
                .UploadFileAsync(file.InputStream, fileName);

            // TODO: Save to DB
            // SaveUserProfileImage(userid, url);

            ViewBag.Url = url;

            return View();
        }
        [HttpPost]
        public async Task<ActionResult> AddDetails(UserDetails details)
        {
            details.Id = Guid.NewGuid().ToString();
            await new CosmosDbService().AddItemAsync(details);
            return RedirectToAction("Details","Student");
        }
        [HttpGet]
        public async Task<ActionResult> Details()
        {
            string userid = (string)Session["User"];

            var data = await new CosmosDbService().GetDetailsAsync<UserDetails>(userid);
            if (data.Count <= 0) 
            {
                return RedirectToAction("AddDetails", "Student");
            }
            var model = new UserDetails
            {
                idnumber = data[0].idnumber,
                surname = data[0].surname,
                date_of_birth = data[0].date_of_birth,
                name = data[0].name
            };

            return View(model);
        }
    }
}
