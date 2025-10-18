
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Oss.Zakat.Data;
using Oss.Zakat.Models;
using Oss.Zakat.Models.Entity;




namespace Oss.Zakat.Controllers
{
    public class TestController : Controller
    {
        public ApplicationDbContext Context { get; }
        public UserManager<ApplicationUser> UserManager { get; }

        public TestController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            Context = context;
            UserManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ZakatMenu()
        {
            return View();
        }


        public IActionResult CenterForZakatManagement()
        {
            return View();
        }
        public IActionResult AboutZakat()
        {
            return View();
        }
        public IActionResult Insaniat()
        {
            return View();
        }

        public IActionResult PayZakatSadakah()
        {
            return View();
        }
        [HttpPost]
        public IActionResult PayZakatSadakah(string Name, decimal Amount, string Email, string Mobile, bool Zakat, bool Condition)
        {
          return  RedirectToAction("PaymentNow", "Transaction", new {  Amount = Amount });
           // return View();
        }
        public IActionResult ZakatCalculate()
        {
            return View();
        }
        public IActionResult ZakatAmount()
        {
            return View();
        }
    }
}

