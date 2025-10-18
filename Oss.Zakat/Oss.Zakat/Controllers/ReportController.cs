using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Oss.Zakat.Data;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;

namespace Oss.Zakat.Controllers
{

    [Authorize(Roles = "SuperAdmin, Admin")]
    public class ReportController : Controller
    {
        public ApplicationDbContext Db { get; }
        public UserManager<ApplicationUser> UserManager { get; }

        public ReportController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            Db = db;
            UserManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ExpenseReportOrg()
        {
            DisburseReportVM ERVM = new DisburseReportVM();

            return View(ERVM);
        }

        public IActionResult ExpenseReportOrgDetails(int? id)
        {
            DisburseReportVM ERVM = new DisburseReportVM();

            return View(ERVM);
        }

        public IActionResult DisburseReport(int? id)
        {
            var model = new DisburseReportVM();

            model.RecepientType = id == null ? 1 : (int)id;

            model.Disburses = (from D in Db.Disburse 
                               join R in Db.Recepient on D.RecepientId equals R.ID
                               where D.RecepientType == model.RecepientType || model.RecepientType == 1
                               select new DisburseVM()
                               {
                                   DisburseId = D.ID,
                                   DisburseDate = D.DisburseDate,
                                   RecepientType = D.RecepientType,
                                   DisburseAmount = D.DisburseAmount,
                                   RecepientName = !string.IsNullOrEmpty(R.OrganizationName) ? R.OrganizationName : R.Name,
                                   RecepientPhone = R.Phone
                               }).ToList();

            return View(model);
        }

        public IActionResult ExpenseReportIndividualDetails(int? id)
        {
            DisburseReportVM ERVM = new DisburseReportVM();
            //if (id == 1)

            return View(ERVM);
        }

        public IActionResult PreferredTypeWiseReport()
        {

            PreferredTypeReportVM PTRVM = new PreferredTypeReportVM();
            //PTRVM.PayPreferredTypeReports = new List<PreferredTypeReport> { p1, p2, p3, p4, p5, p6, p7, p8 };

            return View(PTRVM);
        }
    }
}