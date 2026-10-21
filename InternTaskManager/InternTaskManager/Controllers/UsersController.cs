using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InternTaskManager.Controllers
{
    
    [Authorize(Roles = DbSeeder.AdminRole)]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class UsersController : Controller
    {
        private static readonly string[] AllowedRoles = { DbSeeder.AdminRole, DbSeeder.UserRole };

        private readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: /Users
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();

            var model = new List<UserListItemViewModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserListItemViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? string.Empty,
                    Role = roles.Count > 0 ? string.Join(", ", roles) : "No role"
                });
            }

            return View(model);
        }

        // GET(retrieve): /Users/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateUserViewModel
            {
                Role = DbSeeder.UserRole,
                Roles = BuildRoleList()
            };

            return View(model);
        }

        // POST(create): /Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (!AllowedRoles.Contains(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Please choose a valid role.");
            }

            if (!ModelState.IsValid)
            {
                model.Roles = BuildRoleList();
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.Roles = BuildRoleList();
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.Roles = BuildRoleList();
                return View(model);
            }

            TempData["Success"] = $"User {model.Email} was created with the role {model.Role}.";
            return RedirectToAction(nameof(Index));
        }

        private static List<SelectListItem> BuildRoleList()
        {
            return AllowedRoles.Select(r => new SelectListItem(r, r)).ToList();
        }

        public async Task<IActionResult> Manage()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            var rows = new List<UserRowViewModel>();

            foreach (var u in users.OrderBy(u => u.Email))
            {
                rows.Add(new UserRowViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? "",
                    IsActive = !await _userManager.IsLockedOutAsync(u)
                });
            }
            return View(rows);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User) ||
                await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["Error"] = "You cannot deactivate an admin account.";
                return RedirectToAction(nameof(Manage));
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Message"] = $"{user.Email} has been deactivated.";
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);

            TempData["Message"] = $"{user.Email} has been reactivated.";
            return RedirectToAction(nameof(Manage));
        }
    }
}