using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Oss.Zakat.Data;
using Oss.Zakat.Models;
using Oss.Zakat.Models.Entity;

namespace Oss.Zakat.Controllers
{

    [Authorize(Roles = "SuperAdmin, Admin")]
    public class RecepientController : Controller
    {
        public ApplicationDbContext Db { get; }
        public UserManager<ApplicationUser> UserManager { get; }

        public RecepientController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            Db = db;
            UserManager = userManager;
        }
        public IActionResult Index()
        {
            return View(Db.Recepient.AsEnumerable());
        }
        public IActionResult Create()
        {
            
            return View(new Recepient());
        }

        [HttpPost]
        public IActionResult Create(Recepient model)
        {
            model.Email = model.Email ?? "";
            model.OrganizationName = model.OrganizationName ?? "";
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.UserID = UserManager.GetUserId(HttpContext.User);
            model.DBUser = User.Identity.Name;
            Db.Recepient.Add(model);
            if (Db.SaveChanges() > 0)
            {
                ViewBag.Message = "Successful";
            }
            
            return View(model);
        }
    }
}