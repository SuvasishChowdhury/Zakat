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
    public class Hadith_ClassController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManager<ApplicationUser> UserManager { get; }

        public Hadith_ClassController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
           
            _context = context;
            UserManager = userManager;
        }

        // GET: Hadith_Class
        public async Task<IActionResult> Index()
        {
            return View(await _context.Hadith_Classes.ToListAsync());
        }


        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Hadith_Class/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Create(Hadith_Class hadith_Class)
        {
            if (ModelState.IsValid)
            {
                hadith_Class.UserID = UserManager.GetUserId(HttpContext.User);
                hadith_Class.DBUser = User.Identity.Name;
                _context.Add(hadith_Class);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hadith_Class);
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hadith_Class = await _context.Hadith_Classes.FindAsync(id);
            if (hadith_Class == null)
            {
                return NotFound();
            }
            return View(hadith_Class);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int id, Hadith_Class hadith_Class)
        {
            if (id != hadith_Class.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    hadith_Class.UserID = UserManager.GetUserId(HttpContext.User);
                    hadith_Class.DBUser = User.Identity.Name;
                    _context.Update(hadith_Class);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Hadith_ClassExists(hadith_Class.ID))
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
            return View(hadith_Class);
        }


        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hadith_Class = await _context.Hadith_Classes
                .FirstOrDefaultAsync(m => m.ID == id);
            if (hadith_Class == null)
            {
                return NotFound();
            }

            return View(hadith_Class);
        }

        // POST: Hadith_Class/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hadith_Class = await _context.Hadith_Classes.FindAsync(id);
            _context.Hadith_Classes.Remove(hadith_Class);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Hadith_ClassExists(int id)
        {
            return _context.Hadith_Classes.Any(e => e.ID == id);
        }
    }
}
