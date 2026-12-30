using CineMixBooking.Models;
using CineMixBooking.Services.Interfaces;
using CineMixBooking.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMixBooking.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = SD.SuperAdminRole)]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IAuditLogService _auditLogService;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IAuditLogService auditLogService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _auditLogService = auditLogService;
    }

    // GET: Admin/Users
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        var rolesMap = new Dictionary<string, IList<string>>();
        foreach (var u in users)
        {
            rolesMap[u.Id] = await _userManager.GetRolesAsync(u);
        }
        ViewBag.UserRoles = rolesMap;

        var currentUser = await _userManager.GetUserAsync(User);
        ViewBag.CurrentUserId = currentUser?.Id;
        ViewBag.IsCurrentUserOwner = currentUser?.IsOwner ?? false;

        return View(users);
    }

    // GET: Admin/Users/Create
    public async Task<IActionResult> Create()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        ViewBag.Roles = roles;
        return View();
    }

    // POST: Admin/Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,City,Address")] ApplicationUser user, string password, string role)
    {
        if (ModelState.IsValid && !string.IsNullOrWhiteSpace(password) && !string.IsNullOrWhiteSpace(role))
        {
            user.UserName = user.Email;
            user.EmailConfirmed = true;

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role);

                var currentUser = await _userManager.GetUserAsync(User);
                await _auditLogService.LogActionAsync(
                    currentUser?.Id,
                    currentUser?.Email ?? "Unknown",
                    SD.SuperAdminRole,
                    "Created User",
                    "User",
                    $"Created user {user.Email} with role {role}"
                );

                TempData["ToastSuccess"] = "User created successfully.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        var roles = await _roleManager.Roles.ToListAsync();
        ViewBag.Roles = roles;
        return View(user);
    }

    // GET: Admin/Users/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent editing the Owner account
        if (user.IsOwner && currentUser?.Id != user.Id)
        {
            ModelState.AddModelError(string.Empty, "You cannot edit the Owner account.");
            return View("Error");
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var roles = await _roleManager.Roles.ToListAsync();

        ViewBag.Roles = roles;
        ViewBag.UserRoles = userRoles;
        ViewBag.IsOwner = user.IsOwner;
        ViewBag.CurrentUserId = currentUser?.Id;
        ViewBag.IsSelf = currentUser?.Id == user.Id;

        return View(user);
    }

    // POST: Admin/Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("Id,FirstName,LastName,Email,City,Address,ProfileImage")] ApplicationUser user)
    {
        if (id != user.Id)
            return NotFound();

        var existingUser = await _userManager.FindByIdAsync(id);
        if (existingUser == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent editing the Owner account
        if (existingUser.IsOwner && currentUser?.Id != existingUser.Id)
        {
            ModelState.AddModelError(string.Empty, "You cannot edit the Owner account.");
            return View("Error");
        }

        if (ModelState.IsValid)
        {
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.City = user.City;
            existingUser.Address = user.Address;
            existingUser.ProfileImage = user.ProfileImage;

            var result = await _userManager.UpdateAsync(existingUser);
            if (result.Succeeded)
            {
                await _auditLogService.LogActionAsync(
                    currentUser?.Id,
                    currentUser?.Email ?? "Unknown",
                    SD.SuperAdminRole,
                    "Edited User",
                    "User",
                    $"Edited user {existingUser.Email}"
                );

                TempData["ToastSuccess"] = "User updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        var roles = await _roleManager.Roles.ToListAsync();
        var userRoles = await _userManager.GetRolesAsync(existingUser);
        var editCurrentUser = await _userManager.GetUserAsync(User);
        ViewBag.Roles = roles;
        ViewBag.UserRoles = userRoles;
        ViewBag.IsOwner = existingUser.IsOwner;
        ViewBag.CurrentUserId = editCurrentUser?.Id;
        ViewBag.IsSelf = editCurrentUser?.Id == existingUser.Id;

        return View(existingUser);
    }

    // POST: Admin/Users/ChangeRole/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string newRole)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent changing the Owner's role (no one, including the Owner, may change it)
        if (user.IsOwner)
        {
            TempData["ToastError"] = "You cannot change the Owner's role.";
            return Json(new { success = false, message = "You cannot change the Owner's role." });
        }

        // Prevent changing your own role
        if (currentUser?.Id == user.Id)
        {
            TempData["ToastError"] = "You cannot change your own role.";
            return Json(new { success = false, message = "You cannot change your own role." });
        }

        if (string.IsNullOrWhiteSpace(newRole))
        {
            TempData["ToastError"] = "Role is required.";
            return Json(new { success = false, message = "Role is required." });
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        // Remove all current roles
        await _userManager.RemoveFromRolesAsync(user, currentRoles);

        // Add new role
        var result = await _userManager.AddToRoleAsync(user, newRole);
        if (result.Succeeded)
        {
            await _auditLogService.LogActionAsync(
                currentUser?.Id,
                currentUser?.Email ?? "Unknown",
                SD.SuperAdminRole,
                "Changed Role",
                "User",
                $"Changed user {user.Email} role to {newRole}"
            );

            TempData["ToastSuccess"] = "Role updated successfully.";
            return Json(new { success = true, message = "Role updated successfully." });
        }

        TempData["ToastError"] = "Failed to update role.";
        return Json(new { success = false, message = "Failed to update role." });
    }

    // POST: Admin/Users/Lock/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(string id, int days)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent locking the Owner account (no one may lock the Owner)
        if (user.IsOwner)
        {
            TempData["ToastError"] = "You cannot lock the Owner account.";
            return Json(new { success = false, message = "You cannot lock the Owner account." });
        }

        // Prevent locking your own account
        if (currentUser?.Id == user.Id)
        {
            TempData["ToastError"] = "You cannot lock your own account.";
            return Json(new { success = false, message = "You cannot lock your own account." });
        }

        var lockoutEndDate = DateTimeOffset.UtcNow.AddDays(days);
        user.LockoutEnd = lockoutEndDate;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            await _auditLogService.LogActionAsync(
                currentUser?.Id,
                currentUser?.Email ?? "Unknown",
                SD.SuperAdminRole,
                "Locked User",
                "User",
                $"Locked user {user.Email} for {days} days"
            );

            TempData["ToastSuccess"] = $"User locked temporarily for {days} days.";
            return Json(new { success = true, message = $"User locked temporarily for {days} days." });
        }

        TempData["ToastError"] = "Failed to lock user.";
        return Json(new { success = false, message = "Failed to lock user." });
    }

    // POST: Admin/Users/Ban/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent banning the Owner account (no one may ban the Owner)
        if (user.IsOwner)
        {
            TempData["ToastError"] = "You cannot ban the Owner account.";
            return Json(new { success = false, message = "You cannot ban the Owner account." });
        }

        // Prevent banning your own account
        if (currentUser?.Id == user.Id)
        {
            TempData["ToastError"] = "You cannot ban your own account.";
            return Json(new { success = false, message = "You cannot ban your own account." });
        }

        // Permanent ban = lockout for 100 years
        user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            await _auditLogService.LogActionAsync(
                currentUser?.Id,
                currentUser?.Email ?? "Unknown",
                SD.SuperAdminRole,
                "Banned User",
                "User",
                $"Permanently banned user {user.Email}"
            );

            TempData["ToastSuccess"] = "User permanently banned.";
            return Json(new { success = true, message = "User permanently banned." });
        }

        TempData["ToastError"] = "Failed to ban user.";
        return Json(new { success = false, message = "Failed to ban user." });
    }

    // POST: Admin/Users/Unlock/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent unlocking the Owner account
        if (user.IsOwner)
        {
            TempData["ToastError"] = "You cannot unlock the Owner account.";
            return Json(new { success = false, message = "You cannot unlock the Owner account." });
        }

        // Prevent unlocking your own account if it's locked
        if (currentUser?.Id == user.Id && user.LockoutEnd > DateTimeOffset.UtcNow)
        {
            TempData["ToastError"] = "You cannot unlock your own account.";
            return Json(new { success = false, message = "You cannot unlock your own account." });
        }

        user.LockoutEnd = null;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            await _auditLogService.LogActionAsync(
                currentUser?.Id,
                currentUser?.Email ?? "Unknown",
                SD.SuperAdminRole,
                "Unlocked User",
                "User",
                $"Unlocked user {user.Email}"
            );

            TempData["ToastSuccess"] = "User unlocked successfully.";
            return Json(new { success = true, message = "User unlocked successfully." });
        }

        TempData["ToastError"] = "Failed to unlock user.";
        return Json(new { success = false, message = "Failed to unlock user." });
    }

    // POST: Admin/Users/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        // Prevent deleting the Owner account (no one may delete the Owner)
        if (user.IsOwner)
        {
            TempData["ToastError"] = "You cannot delete the Owner account.";
            return Json(new { success = false, message = "You cannot delete the Owner account." });
        }

        // Prevent deleting your own account
        if (currentUser?.Id == user.Id)
        {
            TempData["ToastError"] = "You cannot delete your own account.";
            return Json(new { success = false, message = "You cannot delete your own account." });
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            await _auditLogService.LogActionAsync(
                currentUser?.Id,
                currentUser?.Email ?? "Unknown",
                SD.SuperAdminRole,
                "Deleted User",
                "User",
                $"Deleted user {user.Email}"
            );

            TempData["ToastSuccess"] = "User deleted successfully.";
            return Json(new { success = true, message = "User deleted successfully." });
        }

        TempData["ToastError"] = "Failed to delete user.";
        return Json(new { success = false, message = "Failed to delete user." });
    }

    // GET: Admin/Users/Details/5
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var userRoles = await _userManager.GetRolesAsync(user);
        ViewBag.UserRoles = userRoles;
        ViewBag.IsOwner = user.IsOwner;

        return View(user);
    }

    private string GetUserStatus(ApplicationUser user)
    {
        if (user.IsOwner)
            return "Owner";

        if (user.LockoutEnd == null)
            return "Active";

        if (user.LockoutEnd > DateTimeOffset.UtcNow)
        {
            if (user.LockoutEnd.Value.Year > DateTimeOffset.UtcNow.AddYears(50).Year)
                return "Permanently Banned";
            return "Temporarily Locked";
        }

        return "Active";
    }
}
