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
    public class success_storyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManager<ApplicationUser> UserManager { get; }

        public success_storyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            UserManager = userManager;
        }

        [AllowAnonymous]
        // GET: success_story
        public async Task<IActionResult> Index()
        {
            return View(await _context.success_Stories.ToListAsync());
        }



        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: success_story/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Create(success_story success_story)
        {
            if (ModelState.IsValid)
            {
                success_story.UserID = UserManager.GetUserId(HttpContext.User);
                success_story.DBUser = User.Identity.Name;
                _context.Add(success_story);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(success_story);
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var success_story = await _context.success_Stories.FindAsync(id);
            if (success_story == null)
            {
                return NotFound();
            }
            return View(success_story);
        }

        // POST: success_story/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Edit(int id, success_story success_story)
        {
            if (id != success_story.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    success_story.UserID = UserManager.GetUserId(HttpContext.User);
                    success_story.DBUser = User.Identity.Name;
                    _context.Update(success_story);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!success_storyExists(success_story.ID))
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
            return View(success_story);
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var success_story = await _context.success_Stories
                .FirstOrDefaultAsync(m => m.ID == id);
            if (success_story == null)
            {
                return NotFound();
            }

            return View(success_story);
        }

        // POST: success_story/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success_story = await _context.success_Stories.FindAsync(id);
            _context.success_Stories.Remove(success_story);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool success_storyExists(int id)
        {
            return _context.success_Stories.Any(e => e.ID == id);
        }
    }
}
