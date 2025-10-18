using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Oss.Zakat.Data;
using Oss.Zakat.Models.Content;
using Oss.Zakat.Models.Entity;

namespace Oss.Zakat.Controllers
{
    public class about_zakatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManager<ApplicationUser> UserManager { get; }

        public about_zakatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            UserManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _context.about_Zakats.ToListAsync());
        }

        // GET: about_zakat/Create
        //[Authorize(Roles = "Admin")]

        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: about_zakat/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Create(about_zakat about_zakat)
        {
            if (ModelState.IsValid)
            {
                about_zakat.UserID = UserManager.GetUserId(HttpContext.User);
                about_zakat.DBUser = User.Identity.Name;
                _context.Add(about_zakat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(about_zakat);
        }


        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about_zakat = await _context.about_Zakats.FindAsync(id);
            if (about_zakat == null)
            {
                return NotFound();
            }
            return View(about_zakat);
        }

        // POST: about_zakat/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int id, about_zakat about_zakat)
        {
            if (id != about_zakat.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    about_zakat.UserID = UserManager.GetUserId(HttpContext.User);
                    about_zakat.DBUser = User.Identity.Name;
                    _context.Update(about_zakat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!about_zakatExists(about_zakat.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(about_zakat);
        }

        // GET: about_zakat/Delete/5
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about_zakat = await _context.about_Zakats
                .FirstOrDefaultAsync(m => m.ID == id);
            if (about_zakat == null)
            {
                return NotFound();
            }
            else
            {
                await DeleteConfirmed(about_zakat.ID);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: about_zakat/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin, Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var about_zakat = await _context.about_Zakats.FindAsync(id);
            _context.about_Zakats.Remove(about_zakat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool about_zakatExists(int id)
        {
            return _context.about_Zakats.Any(e => e.ID == id);
        }
    }
}
