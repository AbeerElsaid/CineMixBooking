using CineMixBooking.Areas.Identity.ViewModels;
using CineMixBooking.Data;
using CineMixBooking.Models;
using CineMixBooking.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;

namespace CineMixBooking.Areas.Identity.Controllers;

[Area("Identity")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IAuthenticationSchemeProvider _schemeProvider;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext context,
        IEmailSender emailSender,
        IAuthenticationSchemeProvider schemeProvider)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _emailSender = emailSender;
        _schemeProvider = schemeProvider;
    }

    // ==================== REGISTER ====================
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            // Assign default Customer role
            await _userManager.AddToRoleAsync(user, SD.CustomerRole);

            // Generate a secure 6-digit OTP
            var otpCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            var userOtp = new ApplicationUserOTP
            {
                OTPNumber = otpCode,
                CreatedAt = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                ApplicationUserId = user.Id
            };

            _context.ApplicationUserOTPs.Add(userOtp);
            await _context.SaveChangesAsync();

            // Send confirmation email (English Only)
            var subject = "CineMix Booking - Verify Your Email";
            var htmlMessage = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; background-color: #111; color: #fff; border-radius: 10px;'>
                    <h2 style='color: #f5c518;'>Welcome to CineMix Booking, {user.FirstName}!</h2>
                    <p>Thank you for registering. Please use the following 6-digit code to verify your email address:</p>
                    <div style='font-size: 28px; font-weight: bold; letter-spacing: 6px; padding: 15px; background: #222; text-align: center; border-radius: 8px; color: #f5c518;'>
                        {otpCode}
                    </div>
                    <p style='margin-top: 15px; color: #aaa;'>This code will expire in 10 minutes.</p>
                </div>";

            await _emailSender.SendEmailAsync(user.Email, subject, htmlMessage);

            return RedirectToAction(nameof(VerifyOtp), new { email = user.Email });
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    // ==================== VERIFY OTP ====================
    [HttpGet]
    public IActionResult VerifyOtp(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToAction(nameof(Register));

        return View(new VerifyOtpViewModel { Email = email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email address.");
            return View(model);
        }

        var otpRecord = await _context.ApplicationUserOTPs
            .Where(o => o.ApplicationUserId == user.Id && o.OTPNumber == model.OtpCode && !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRecord == null || otpRecord.ValidTo < DateTime.UtcNow)
        {
            ModelState.AddModelError(string.Empty, "Invalid or expired OTP code.");
            return View(model);
        }

        // Mark OTP as used and confirm user email
        otpRecord.IsUsed = true;
        user.EmailConfirmed = true;

        await _context.SaveChangesAsync();
        await _userManager.UpdateAsync(user);

        // Sign the user in automatically after verification
        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction("Index", "Home", new { area = "Customer" });
    }

    // ==================== LOGIN ====================
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Your account is locked due to multiple failed attempts. Please try again later.");
            return View(model);
        }

        if (result.IsNotAllowed)
        {
            ModelState.AddModelError(string.Empty, "Please verify your email address before logging in.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    // ==================== LOGOUT ====================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home", new { area = "Customer" });
    }

    // ==================== PROFILE ====================
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var roles = await _userManager.GetRolesAsync(user);

        var model = new ProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            City = user.City,
            Address = user.Address,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles.ToList()
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                model.Email = currentUser.Email ?? model.Email;
                model.EmailConfirmed = currentUser.EmailConfirmed;
                model.Roles = (await _userManager.GetRolesAsync(currentUser)).ToList();
            }
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.City = model.City;
        user.Address = model.Address;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.Email = user.Email ?? model.Email;
            model.EmailConfirmed = user.EmailConfirmed;
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return View(model);
        }

        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    // ==================== ACCESS DENIED ====================
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // ==================== EXTERNAL LOGINS (Google / Microsoft / Facebook) ====================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExternalLogin(string provider, string? returnUrl = null)
    {
        var schemes = await _schemeProvider.GetAllSchemesAsync();
        if (!schemes.Any(s => s.Name == provider))
        {
            TempData["Error"] = $"{provider} login is not configured.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { area = "Identity", returnUrl });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        returnUrl ??= Url.Action("Index", "Home", new { area = "Customer" });

        if (remoteError != null)
        {
            ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
            return RedirectToAction(nameof(Login));
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            return RedirectToAction(nameof(Login));
        }

        // 1. If the user already linked this external login, sign them in directly
        var signInResult = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false,
            bypassTwoFactor: true);

        if (signInResult.Succeeded)
        {
            return LocalRedirect(returnUrl!);
        }

        // 2. Otherwise, get user info from Google / Microsoft / Facebook claims.
        // Standard claim type first, then raw "email" claim as a fallback.
        var email = info.Principal.FindFirstValue(ClaimTypes.Email)
         ?? info.Principal.FindFirstValue("email");
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Could not retrieve email from the external provider.";
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "User";
            var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "";

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true // Trusted provider already verified the email
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                TempData["Error"] = "Could not create your account. Please try again.";
                return RedirectToAction(nameof(Login));
            }

            await _userManager.AddToRoleAsync(user, SD.CustomerRole);
        }

        // Link the external login to the user account and sign in
        await _userManager.AddLoginAsync(user, info);
        await _signInManager.SignInAsync(user, isPersistent: false);

        return LocalRedirect(returnUrl!);
    }
}