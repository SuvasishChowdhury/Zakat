using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Oss.Zakat.Data;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;

namespace Oss.Zakat.Controllers
{
    public class CalculatorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CalculatorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Calculators
        public IActionResult Index()
        {
            //return View(await _context.Calculators.ToListAsync());
            return View();
        }
        public IActionResult Cal(decimal value)
        {
            CalculatorVM model = new CalculatorVM();
            model.NisabValue = _context.NisabValue.FirstOrDefault().NisabAmount;
            model.NisabRate = _context.NisabValue.FirstOrDefault().NisabRate;
            return View(model);
        }
        [HttpPost]
        public IActionResult Cal(CalculatorVM model)
        {
            return View(model);
        }

        public IActionResult ZakatCalculate(decimal value)
        {
            CalculatorVM model = new CalculatorVM();
            model.NisabValue = _context.NisabValue.FirstOrDefault().NisabAmount;
            model.NisabRate = _context.NisabValue.FirstOrDefault().NisabRate;
            return View(model);
        }
        [HttpGet]
        public IActionResult ZakatCalculationResult(float ta, float tl, float tt, float zv)
        {
            CalculatorVM model = new CalculatorVM();
            model.TotalAsset = Convert.ToDecimal(ta);
            model.TotalLiabilities = Convert.ToDecimal(tl);
            model.CalCulated_Amount = Convert.ToDecimal(tt);
            model.NisabValue = Convert.ToDecimal(zv);
            return View(model);
        }
    }
}
