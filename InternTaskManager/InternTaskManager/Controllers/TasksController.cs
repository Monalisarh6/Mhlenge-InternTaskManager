using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InternTaskManager.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TasksController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private bool IsAdmin => User.IsInRole(DbSeeder.AdminRole);

        private bool CanAccess(TaskItem task) =>
            IsAdmin || task.AssignedToUserId == _userManager.GetUserId(User);

        // GET: /Tasks
        public async Task<IActionResult> Index()
        {
            var query = _context.TaskItems.AsQueryable();

            if (!IsAdmin)
            {
                var userId = _userManager.GetUserId(User);
                query = query.Where(t => t.AssignedToUserId == userId);
            }

            var tasks = await query.OrderBy(t => t.DueDate).ToListAsync();
            await LoadAssigneeNamesAsync(tasks);

            return View(tasks);
        }

        // GET: /Tasks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            if (!CanAccess(task))
            {
                return Forbid();
            }

            await LoadAssigneeNamesAsync(new[] { task });
            return View(task);
        }

        // GET: /Tasks/Create
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Create()
        {
            await LoadAssignableUsersAsync(null);
            return View();
        }

        // POST: /Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Create(TaskItem task)
        {
            await ValidateAssigneeAsync(task);

            if (!ModelState.IsValid)
            {
                await LoadAssignableUsersAsync(task.AssignedToUserId);
                return View(task);
            }

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Tasks/Edit/5
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var task = await _context.TaskItems.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            await LoadAssignableUsersAsync(task.AssignedToUserId);
            return View(task);
        }

        // POST: /Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return NotFound();
            }

            await ValidateAssigneeAsync(task);

            if (!ModelState.IsValid)
            {
                await LoadAssignableUsersAsync(task.AssignedToUserId);
                return View(task);
            }

            _context.TaskItems.Update(task);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Tasks/Delete/5
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        // POST: /Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task != null)
            {
                _context.TaskItems.Remove(task);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Tasks/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, TaskItemStatus status)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            if (!CanAccess(task))
            {
                return Forbid();
            }

            task.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------- helpers ----------

        // The form can send any text, so check the assignee on the server.
        private async Task ValidateAssigneeAsync(TaskItem task)
        {
            if (string.IsNullOrEmpty(task.AssignedToUserId))
            {
                return;
            }

            var user = await _userManager.FindByIdAsync(task.AssignedToUserId);

            if (user == null || !await _userManager.IsInRoleAsync(user, DbSeeder.UserRole))
            {
                ModelState.AddModelError(nameof(TaskItem.AssignedToUserId), "Please choose a valid intern.");
            }
        }

        // Fills the "Assigned to" dropdown with users in the User role.
        private async Task LoadAssignableUsersAsync(string? selectedId)
        {
            var users = await _userManager.GetUsersInRoleAsync(DbSeeder.UserRole);
            ViewBag.AssignableUsers = new SelectList(users.OrderBy(u => u.Email), "Id", "Email", selectedId);
        }

        // Builds an id to email lookup so pages can show who a task belongs to.
        private async Task LoadAssigneeNamesAsync(IEnumerable<TaskItem> tasks)
        {
            var ids = tasks
                .Where(t => t.AssignedToUserId != null)
                .Select(t => t.AssignedToUserId!)
                .Distinct()
                .ToList();

            ViewBag.Assignees = await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? string.Empty);
        }
    }
}