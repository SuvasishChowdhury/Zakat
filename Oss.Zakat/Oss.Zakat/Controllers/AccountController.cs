using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;
using MailKit.Net.Smtp;
using MailKit;
using MimeKit;

namespace Oss.Zakat.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public ILogger<AccountController> Logger { get; }

        public AccountController(UserManager<ApplicationUser> _userManager,
                                    SignInManager<ApplicationUser> _signInManager,
                                        ILogger<AccountController> logger)
        {
            this.userManager = _userManager;
            this.signInManager = _signInManager;
            Logger = logger;
        }
        public async Task<IActionResult> Login(string returnUrl)
        {
            LoginVM model = new LoginVM
            {
                ReturnUrl = returnUrl,
                ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList()
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model, string returnUrl)
        {
            model.ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.UserName);
                var result = await signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
                if(user != null && !user.EmailConfirmed && await userManager.CheckPasswordAsync(user, model.Password))
                {
                    ModelState.AddModelError(string.Empty, "Email not confirmed yet!");
                    return View(model);
                }
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid Login Attempt.");

                return View(model);
            }
            else
            {
                return View(model);
            }

            // return RedirectToAction("Login");
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult ExternalLogin(string provider, string returnUrl)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl });
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        public async Task<IActionResult> ExternalLoginCallback( string returnUrl = null, string remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            LoginVM model = new LoginVM
            {
                ReturnUrl = returnUrl,
                ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList()
            };

            if(remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return View("Login", model);
            }
            var info = await signInManager.GetExternalLoginInfoAsync();
            if(info == null)
            {
                ModelState.AddModelError(string.Empty, $"Error loading external login information.");
                return View("Login", model);
            }
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            ApplicationUser user = null;
            if(user != null)
            {
                user = await userManager.FindByEmailAsync(email);
                if (user != null && !user.EmailConfirmed)
                {
                    ModelState.AddModelError(string.Empty, "Email not confirmed yet!");
                    return View(model);
                }
            }
            var signInResult = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey
                                                                    , isPersistent: false, bypassTwoFactor: true);

            if (signInResult.Succeeded)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                if(email != null)
                {
                    if(user == null)
                    {
                        user = new ApplicationUser
                        {
                            UserName = info.Principal.FindFirstValue(ClaimTypes.Name),
                            Email = info.Principal.FindFirstValue(ClaimTypes.Email)
                        };
                        await userManager.CreateAsync(user);
                    }
                    await userManager.AddLoginAsync(user, info);
                    await signInManager.SignInAsync(user, isPersistent: false);

                    return LocalRedirect(returnUrl);
                }
                ViewBag.Title = $"Email claim not receive from :{info.LoginProvider}";
                ViewBag.ErrorMessage = "Please Contact support on www.beacon.com";
                return View("Error");
            }
            //return View("Login", model);

        }
        //[HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        public IActionResult NotFound(string message)
        {
            ViewBag.Message = message;
            return View();
        }


        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }
        
        [AcceptVerbs("get", "post")]
        [AllowAnonymous]
        public async Task<IActionResult> IsEmailInUse(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if(user == null)
            {
                return Json(true);
            }
            else
            {
                return Json($"This email {email} is already in use.");
            }
        }
        [AcceptVerbs("get", "post")]
        [AllowAnonymous]
        public async Task<IActionResult> IsUserNameInUse(string Name)
        {
            var user = await userManager.FindByNameAsync(Name);
            if (user == null)
            {
                return Json(true);
            }
            else
            {
                return Json($"This Username {Name} is already in use.");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterVM model)
        {

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Name,
                    Email = model.Email,
                    PhoneNumber = model.Phone,
                    Address = model.Address,
                    City = model.City,
                    PostCode = model.PostCode,
                    Country = model.Country
                };
                if (!signInManager.IsSignedIn(User))
                {
                    user.UserType = 4;
                }
                else
                {
                    user.UserType = 3;
                }
                string pass = model.Password;
                var result = await userManager.CreateAsync(user, pass);

                if (result.Succeeded)
                {
                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    var confirmationLink = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token = token }, Request.Scheme);
                    Logger.Log(LogLevel.Warning, confirmationLink);

                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress("Bono Chy", "developerbono@gmail.com"));
                    message.To.Add(new MailboxAddress("Client Address", user.Email));
                    message.Subject = "Confirmation Email";
                    message.Body = new TextPart("plain")
                    {
                        Text = confirmationLink
                    };

                    using(var client  = new SmtpClient())
                    {
                        await client.ConnectAsync("smtp.gmail.com", 587, false).ConfigureAwait(false);
                        await client.AuthenticateAsync("developerbono@gmail.com", "Zerocool").ConfigureAwait(false);
                        await client.SendAsync(message).ConfigureAwait(false);
                        await client.DisconnectAsync(true).ConfigureAwait(false);
                    }

                    if (!signInManager.IsSignedIn(User))
                    {
                    }
                    else
                    {
                    }

                    if (signInManager.IsSignedIn(User) && User.IsInRole("Admin"))
                    {
                        await userManager.AddToRoleAsync(user, "Admin");
                        return RedirectToAction("ListUser", "Administration");
                    }
                    else
                    {
                        await userManager.AddToRoleAsync(user, "Visitor");
                    }
                    ViewBag.ErrorTitle = "Registration Successful.";
                    ViewBag.ErrorMessage = $"Before you can login please confirm your" +
                        "email, by confirmation clicking on the link we have emailed you.";
                    return View("Error");
                    //await signInManager.SignInAsync(user, isPersistent: false);
                    //return RedirectToAction("PaymentNow", "Transaction");
                }

                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }
            else
            {
                return View(model);
            }
            
           // return RedirectToAction("Login");
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if(userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await userManager.FindByIdAsync(userId);
            if(user == null)
            {
                ViewBag.ErrorMessage = $"The User ID {userId} is invalid.";
                return View("NotFound");
            }
            var result = await userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return View();
            }
            ViewBag.ErrorTitle = "Email Cannot be confirmed.";
            return View("Error");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if(user !=null && await userManager.IsEmailConfirmedAsync(user))
                {
                    var token = await userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);
                    Logger.Log(LogLevel.Warning, passwordResetLink);
                    var message = new MimeMessage();
                    
                    message.From.Add(new MailboxAddress("Bono Chy", "developerbono@gmail.com"));
                    message.To.Add(new MailboxAddress("Client Address", user.Email));
                    message.Subject = "Confirmation Email";
                    message.Body = new TextPart("plain")
                    {
                        Text = passwordResetLink
                    };

                    using (var client = new SmtpClient())
                    {
                        await client.ConnectAsync("smtp.gmail.com", 587, false).ConfigureAwait(false);
                        await client.AuthenticateAsync("developerbono@gmail.com", "Zerocool").ConfigureAwait(false);
                        await client.SendAsync(message).ConfigureAwait(false);
                        await client.DisconnectAsync(true).ConfigureAwait(false);
                    }
                    return View("ForgotPasswordConfirmation");
                }
                return View("ForgotPasswordConfirmation");

            }
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult ResetPassword(string token, string email)
        {
            if(token == null || email == null)
            {
                ModelState.AddModelError("", "Invalid Passwort token login");
            }
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await userManager.ResetPasswordAsync(user, model.Token, model.Password);
                    if (result.Succeeded)
                    {
                        return View("ResetPasswordConfirmation");
                    }
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
                return View("ResetPasswordConfirmation");

            }
            return View(model);
        }
    }
}   