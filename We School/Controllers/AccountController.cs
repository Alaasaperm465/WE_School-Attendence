using DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using We_School.Models;

namespace We_School.Controllers;

public sealed class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName.Trim()
        };
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var messageKey = error.Code switch
                {
                    "DuplicateUserName" => "Identity_DuplicateUserName",
                    "DuplicateEmail" => "Identity_DuplicateEmail",
                    "InvalidUserName" => "Identity_InvalidUserName",
                    "PasswordTooShort" => "Identity_PasswordTooShort",
                    "PasswordRequiresNonAlphanumeric" => "Identity_PasswordRequiresNonAlphanumeric",
                    "PasswordRequiresDigit" => "Identity_PasswordRequiresDigit",
                    "PasswordRequiresLower" => "Identity_PasswordRequiresLower",
                    "PasswordRequiresUpper" => "Identity_PasswordRequiresUpper",
                    "PasswordRequiresUniqueChars" => "Identity_PasswordRequiresUniqueChars",
                    _ => "Identity_DefaultError"
                };
                ModelState.AddModelError(string.Empty, localizer[messageKey].Value);
            }

            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? localizer["This account is temporarily locked. Please try again later."].Value
            : localizer["Invalid email or password."].Value);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
