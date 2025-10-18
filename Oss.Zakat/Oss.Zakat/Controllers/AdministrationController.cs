using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Oss.Zakat.Data;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;
using Oss.Zakat.Services;
using Oss.Zakat.SSLCommerz;

namespace Oss.Zakat.Controllers
{
    [Authorize(Roles ="SuperAdmin, Admin")]
    public class AdministrationController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;

        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ILogger<AdministrationController> logger;
        private readonly IOptions<SSLCommerzAuthentication> ssl;
        private readonly IntegrationService _integrationService;

        public AdministrationController(ApplicationDbContext db,
                                        RoleManager<IdentityRole> roleManager,
                                        UserManager<ApplicationUser> userManager,
                                        SignInManager<ApplicationUser> _signInManager,
                                        ILogger<AdministrationController> logger,
                                        IOptions<SSLCommerzAuthentication> ssl)
        {
            this.db = db;
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.signInManager = _signInManager;
            this.logger = logger;
            this.ssl = ssl;
            _integrationService = new IntegrationService(db, userManager, signInManager, ssl);
        }

        // [Authorize(Roles = "SuperAdmin")]
        public IActionResult Index()
        {
            var roles = roleManager.Roles;
            return View(roles);
        }

        // [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RoleCreate(string id)
        {
            CreateRoleVM model = new CreateRoleVM();
            var role = await roleManager.FindByIdAsync(id);
            if(role != null)
            {
                model = new CreateRoleVM
                {
                    Id = role.Id,
                    RoleName = role.Name
                };
            }
            return View(model);
        }
        [HttpPost]
        // [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RoleCreate(CreateRoleVM model)
        {

            if (ModelState.IsValid)
            {
                if(model.Id == null)
                {
                    IdentityRole role = new IdentityRole
                    {
                        Name = model.RoleName
                    };
                    IdentityResult result = await roleManager.CreateAsync(role);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index");
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
                else
                {
                    var role = await roleManager.FindByIdAsync(model.Id);
                    role.Name = model.RoleName;
                    await roleManager.UpdateAsync(role);
                    return RedirectToAction("Index");

                }
            }
            return View(model);
        }

        // [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> EditUserRole(string roleId)
        {
            ViewBag.RoleId = roleId;
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role With Id = {roleId} cannot be found!";
                return RedirectToAction("NotFound", "Account");
            }
            var model = new List<UserRoleVM>();
            foreach(var user in userManager.Users)
            {
                var userRoleVM = new UserRoleVM
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };
                if(await userManager.IsInRoleAsync(user, role.Name))
                {
                    userRoleVM.IsSelected = true;
                }
                else
                {
                    userRoleVM.IsSelected = false;
                }
                model.Add(userRoleVM);
            }
            return View(model);
        }
        [HttpPost]
        //[Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> EditUserRole(List<UserRoleVM> model, string roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                string ErrorMessage = $"Role With Id = {roleId} cannot be found!";
                return RedirectToAction("NotFound", "Account", new { message = ErrorMessage});
            }
            for (int i = 0; i<model.Count; i++)
            {
                var user = await userManager.FindByIdAsync(model[i].UserId);

                IdentityResult result = null;
                if (model[i].IsSelected && !(await userManager.IsInRoleAsync(user, role.Name)))
                {
                    result = await userManager.AddToRoleAsync(user, role.Name);
                }
                else if (!model[i].IsSelected && await userManager.IsInRoleAsync(user, role.Name))
                {
                    result = await userManager.RemoveFromRoleAsync(user, role.Name);

                }
                else
                {
                    continue;
                }
                if (result.Succeeded)
                {
                    if (i < (model.Count - 1))
                        continue;
                    else
                        return RedirectToAction("RoleCreate", new { id = roleId });
                }
            }
            return RedirectToAction("RoleCreate", new { id = roleId });

            //return View(model);
        }

        
        public IActionResult ListUser()
        {
            var users = userManager.Users;
            return View(users);
        }

        
        public async Task<IActionResult> AddUser(string userId)
        {
            RegisterVM model = new RegisterVM();
            if (userId != null)
            {
                var ui = await userManager.FindByIdAsync(userId);
                model = new RegisterVM
                {
                    ID = ui.Id,
                    Name = ui.UserName,
                    OrganisationName = ui.OrganizationName,
                    Email = ui.Email,
                    Phone = ui.PhoneNumber,
                    Address = ui.Address,
                    City = ui.City,
                    PostCode = ui.PostCode,
                    Country = ui.Country,
                    Password = ui.PasswordHash,
                    ConfirmPassword = ui.PasswordHash,
                    SecureityStamp = ui.SecurityStamp,
                    ConcurrencyStamp = ui.ConcurrencyStamp
                };
                return View(model);
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AddUser(RegisterVM model)
        {
            if (ModelState.IsValid)
            {

                IdentityResult result = null;
                if (model.ID != null)
                {
                    var user = await userManager.FindByIdAsync(model.ID);
                    user.UserName = model.Name;
                    user.OrganizationName = model.OrganisationName;
                    user.Email = model.Email;
                    user.PhoneNumber = model.Phone;
                    user.City = model.City;
                    user.Address = model.Address;
                    user.PostCode = model.PostCode;
                    user.Country = model.Country;
                    result = await userManager.UpdateAsync(user);
                }
                else
                {
                    var user = new ApplicationUser
                    {
                        UserName = model.Name,
                        Email = model.Email,
                        PhoneNumber = model.Phone,
                        Address = model.Address,
                        City = model.City,
                        PostCode = model.PostCode,
                        Country = model.Country,
                        UserType = 2,
                        OrganizationName = model.OrganisationName
                    };
                    string pass = model.Password;
                    result = await userManager.CreateAsync(user, pass);
                    if (result.Succeeded)
                    {
                        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                        var confirmationLink = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token = token }, Request.Scheme);
                        logger.Log(LogLevel.Warning, confirmationLink);
                        //}
                        var a = await _integrationService.AccountConfirmationByEmailIntegration(confirmationLink, user.Email);
                        await userManager.AddToRoleAsync(user, "Admin");

                        if (signInManager.IsSignedIn(User))
                        {
                            return RedirectToAction("ListUser", "Administration");
                        }
                        ViewBag.ErrorTitle = "Registration Successful.";
                        ViewBag.ErrorMessage = $"Before you can login please confirm your" +
                            "email, by confirmation clicking on the link we have emailed you.";
                        return View("Error");
                        //await signInManager.SignInAsync(user, isPersistent: false);
                        //return RedirectToAction("PaymentNow", "Transaction");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }
            else
            {
                return View(model);
            }
        }
        
        public async Task<IActionResult> EditUser(string userId)
        {
            if(userId != null)
            {
                var ui = await userManager.FindByIdAsync(userId);
                var user = new ApplicationUser
                {
                    Id = ui.Id,
                    UserName = ui.UserName,
                    OrganizationName = ui.OrganizationName,
                    Email = ui.Email,
                    PhoneNumber = ui.PhoneNumber,
                    Address = ui.Address,
                    City = ui.City,
                    PostCode = ui.PostCode,
                    Country = ui.Country
                };
                return View(user);
            }
            return RedirectToAction("ListUser");
        }
        [HttpPost]
        public IActionResult EditUser(ApplicationUser model)
        {
            var users = userManager.Users;
            return View(users);
        }

        public ActionResult NisabValue()
        {
            NisabValueVM nv = new NisabValueVM();
            nv.Datalist = db.NisabValue.Select(n => new NisabValueVM
            {
                ID = n.ID,
                NisabAmount = n.NisabAmount,
                NisabRate = n.NisabRate
            }).ToList();
            return View(nv);
        }

        [HttpPost]
        public ActionResult NisabValue(NisabValueVM model)
        {
            if(model.ID != 0)
            {
                NisabValue nv = db.NisabValue.Find(model.ID);
                nv.NisabAmount = model.NisabAmount;
                db.NisabValue.Update(nv);
                db.SaveChanges();
            }
            model.Datalist = db.NisabValue.Select(n => new NisabValueVM
            {
                ID = n.ID,
                NisabAmount = n.NisabAmount,
                NisabRate = n.NisabRate
            }).ToList();
            return View(model);
        }

        public JsonResult GetNisabValueInfo(int id = 0)
        {
            var info = db.NisabValue.Where(n => n.ID == id).Select(s => new
            {
                id = s.ID,
                amount = s.NisabAmount
            }).FirstOrDefault();
            return Json(info);
        }

    }
}