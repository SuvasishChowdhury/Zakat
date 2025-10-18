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
    
    public class Notice_InfoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManager<ApplicationUser> UserManager { get; }

        public Notice_InfoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            UserManager = userManager;
        }

        // GET: Notice_Info
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Notice_Infos.ToListAsync());
        }

        // GET: Notice_Info/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notice_Info = await _context.Notice_Infos
                .FirstOrDefaultAsync(m => m.ID == id);
            if (notice_Info == null)
            {
                return NotFound();
            }

            return View(notice_Info);
        }

        // GET: Notice_Info/Create

        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Notice_Info/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Create(Notice_Info notice_Info)
        {
            if (ModelState.IsValid)
            {
                notice_Info.UserID = UserManager.GetUserId(HttpContext.User);
                notice_Info.DBUser = User.Identity.Name;
                _context.Add(notice_Info);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(notice_Info);
        }

        // GET: Notice_Info/Edit/5
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notice_Info = await _context.Notice_Infos.FindAsync(id);
            if (notice_Info == null)
            {
                return NotFound();
            }
            return View(notice_Info);
        }

        // POST: Notice_Info/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int id, Notice_Info notice_Info)
        {
            if (id != notice_Info.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    notice_Info.UserID = UserManager.GetUserId(HttpContext.User);
                    notice_Info.DBUser = User.Identity.Name;
                    _context.Update(notice_Info);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Notice_InfoExists(notice_Info.ID))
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
            return View(notice_Info);
        }

        // GET: Notice_Info/Delete/5
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notice_Info = await _context.Notice_Infos
                .FirstOrDefaultAsync(m => m.ID == id);
            if (notice_Info == null)
            {
                return NotFound();
            }

            return View(notice_Info);
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notice_Info = await _context.Notice_Infos.FindAsync(id);
            _context.Notice_Infos.Remove(notice_Info);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Notice_InfoExists(int id)
        {
            return _context.Notice_Infos.Any(e => e.ID == id);
        }
    }
}
