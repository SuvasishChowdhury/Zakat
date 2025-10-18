using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oss.Zakat.Data;
using Oss.Zakat.Models;
using Oss.Zakat.Models.Entity;

namespace Oss.Zakat.Controllers
{
    //[Authorize]
    public class HomeController : Controller
    {
        public ApplicationDbContext _context { get; }
        public UserManager<ApplicationUser> UserManager { get; }

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            UserManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var x = await _context.Programs.ToListAsync();
            return View(x);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
