
using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InternTaskManager.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TasksController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

       //so this display tasks.
        public async Task<IActionResult> Index()
        {
            var tasksQuery = _context.TaskItems
                .Include(t => t.Employee)
                .AsQueryable();

            
            if (User.IsInRole("Admin"))
            {
                var adminTasks = await tasksQuery
                    .OrderBy(t => t.DueDate)
                    .ToListAsync();

                return View(adminTasks);
            }

            // User sees only their assigned tasks
            var userId = _userManager.GetUserId(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.IdentityUserId == userId);

            if (employee == null)
            {
                return View(new List<TaskItem>());
            }

            var userTasks = await tasksQuery
                .Where(t => t.EmployeeId == employee.Id)
                .OrderBy(t => t.DueDate)
                .ToListAsync();

            return View(userTasks);
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var task = await _context.TaskItems
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            
            if (User.IsInRole("User"))
            {
                var userId = _userManager.GetUserId(User);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.IdentityUserId == userId);

                if (employee == null || task.EmployeeId != employee.Id)
                {
                    return Forbid();
                }
            }

            return View(task);
        }

        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadEmployees();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (!task.EmployeeId.HasValue ||
                !await _context.Employees.AnyAsync(e => e.Id == task.EmployeeId))
            {
                ModelState.AddModelError(
                    "EmployeeId",
                    "Please select an employee for this task.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEmployees();
                return View(task);
            }

            task.Status = TaskItemStatus.NotStarted;

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        [Authorize(Roles = "Admin")]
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

            await LoadEmployees();
            return View(task);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return NotFound();
            }

            if (task.EmployeeId.HasValue &&
                !await _context.Employees.AnyAsync(e => e.Id == task.EmployeeId))
            {
                ModelState.AddModelError(
                    "EmployeeId",
                    "The selected employee does not exist.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEmployees();
                return View(task);
            }

            var existingTask = await _context.TaskItems.FindAsync(id);

            if (existingTask == null)
            {
                return NotFound();
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DueDate = task.DueDate;
            existingTask.Status = task.Status;
            existingTask.EmployeeId = task.EmployeeId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.TaskItems
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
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

        
        [HttpPost]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            TaskItemStatus status)
        {
            if (!Enum.IsDefined(typeof(TaskItemStatus), status))
            {
                return BadRequest();
            }

            var userId = _userManager.GetUserId(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.IdentityUserId == userId);

            if (employee == null)
            {
                return Forbid();
            }

            var task = await _context.TaskItems.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            // Make sure this task belongs to the logged-in user
            if (task.EmployeeId != employee.Id)
            {
                return Forbid();
            }

            task.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // LOAD EMPLOYEES FOR THE TASK ASSIGNMENT DROPDOWN
        private async Task LoadEmployees()
        {
            var employees = await _context.Employees
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .ToListAsync();

            ViewBag.Employees = new SelectList(
                employees,
                "Id",
                "FullName"
            );
        }
    }
}
