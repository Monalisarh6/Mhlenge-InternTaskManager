
using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;







[Authorize(Roles = "Admin")]
public class EmployeesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EmployeesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
    /*public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }*/
    // GET employees and search
    public async Task<IActionResult> Index(string searchString)
    {
        var employees = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            employees = employees.Where(e =>
                e.EmployeeNumber.Contains(searchString) ||
                e.FirstName.Contains(searchString) ||
                e.LastName.Contains(searchString) ||
                e.Department.Contains(searchString) ||
                e.Email.Contains(searchString)
            );
        }

        ViewData["CurrentFilter"] = searchString;

        return View(await employees.ToListAsync());
    }
    // GET: EMPLOYEES
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.Id == id);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

   
    public IActionResult Create()
    {
        return View(new RegisterViewModel());
    }

    // POST: EMPLOYEES/Create
    /*[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,EmployeeNumber,FirstName,LastName,Department,Email,LeaveRequests,FullName")] Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(employee);
    }*/

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegisterViewModel model)
    {
        if (await _context.Employees.AnyAsync(e => e.Email == model.Email))
            ModelState.AddModelError(nameof(model.Email), "An employee with this email already exists.");

        if (await _context.Employees.AnyAsync(e => e.EmployeeNumber == model.EmployeeNumber))
            ModelState.AddModelError(nameof(model.EmployeeNumber), "This employee number is already in use.");

        if (!ModelState.IsValid)
            return View(model);

        // Both the login account and the employee are saved, or neither is
        using var transaction = await _context.Database.BeginTransactionAsync();

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var employee = new Employee
        {
            EmployeeNumber = model.EmployeeNumber,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Department = model.Department,
            Email = model.Email,
            IdentityUserId = user.Id
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = $"{employee.FullName} was created and can now log in.";
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    
    public async Task<IActionResult> Edit(int id, Employee employee)
    {
        if (id != employee.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var existingEmployee = await _context.Employees.FindAsync(id);

                if (existingEmployee == null)
                {
                    return NotFound();
                }

                existingEmployee.EmployeeNumber = employee.EmployeeNumber;
                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.Department = employee.Department;
                existingEmployee.Email = employee.Email;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(id))
                {
                    return NotFound();
                }

                throw;
            }
        }

        return View(employee);
    }
    // GET: EMPLOYEES/Delete
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.Id == id);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // POST: EMPLOYEES/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeExists(int? id)
    {
        return _context.Employees.Any(e => e.Id == id);
    }
}
