
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternTaskManager.Models;
using InternTaskManager.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public class LeaveRequestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public LeaveRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string status)
    {
        var leaveRequests = _context.LeaveRequests
            .Include(l => l.Employee)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) &&
            Enum.TryParse<LeaveStatus>(status, out var selectedStatus))
        {
            leaveRequests = leaveRequests.Where(
                l => l.Status == selectedStatus);
        }

        ViewData["CurrentStatus"] = status;

        return View(await leaveRequests.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (leaverequest == null)
        {
            return NotFound();
        }

        return View(leaverequest);
    }

    // GET: LeaveRequests/Create
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("StartDate,EndDate,LeaveType,Reason")]
        LeaveRequest leaverequest)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var employee = await _context.Employees
            .SingleOrDefaultAsync(
                e => e.IdentityUserId == userId);

        if (employee == null)
        {
            return Forbid();
        }

        ModelState.Remove(nameof(LeaveRequest.EmployeeId));
        ModelState.Remove(nameof(LeaveRequest.Employee));
        ModelState.Remove(nameof(LeaveRequest.Status));

        if (ModelState.IsValid)
        {
            leaverequest.EmployeeId = employee.Id;
            leaverequest.Employee = employee;

            leaverequest.Status = LeaveStatus.Pending;

            _context.LeaveRequests.Add(leaverequest);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(leaverequest);
    }

    // GET: LeaveRequests/Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests
            .FindAsync(id);

        if (leaverequest == null)
        {
            return NotFound();
        }

        return View(leaverequest);
    }

    // POST: LeaveRequests/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,StartDate,EndDate,LeaveType,Reason")]
        LeaveRequest leaverequest)
    {
        if (id != leaverequest.Id)
        {
            return NotFound();
        }

        var existingRequest = await _context.LeaveRequests
            .FindAsync(id);

        if (existingRequest == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existingRequest.StartDate = leaverequest.StartDate;
            existingRequest.EndDate = leaverequest.EndDate;
            existingRequest.LeaveType = leaverequest.LeaveType;
            existingRequest.Reason = leaverequest.Reason;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(leaverequest);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (leaverequest == null)
        {
            return NotFound();
        }

        return View(leaverequest);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var leaverequest = await _context.LeaveRequests.FindAsync(id);

        if (leaverequest != null)
        {
            _context.LeaveRequests.Remove(leaverequest);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(int id)
    {
        var leaveRequest = await _context.LeaveRequests.FindAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        leaveRequest.Status = LeaveStatus.Approved;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(int id)
    {
        var leaveRequest = await _context.LeaveRequests.FindAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        leaveRequest.Status = LeaveStatus.Rejected;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool LeaveRequestExists(int? id)
    {
        return _context.LeaveRequests.Any(e => e.Id == id);
    }
}





















/*using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternTaskManager.Models;
using InternTaskManager.Data;
using System.Security.Claims;
public class LeaveRequestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public LeaveRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string status)
    {
        var leaveRequests = _context.LeaveRequests
            .Include(l => l.Employee)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            LeaveStatus selectedStatus = Enum.Parse<LeaveStatus>(status);

            leaveRequests = leaveRequests.Where(l => l.Status == selectedStatus);
        }

        ViewData["CurrentStatus"] = status;

        return View(await leaveRequests.ToListAsync());
    }

   
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(m => m.Id == id);
        if (leaverequest == null)
        {
            return NotFound();
        }

        return View(leaverequest);
    }

  
    public IActionResult Create()
    {
        PopulateEmployees();
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,EmployeeId,Employee,StartDate,EndDate,LeaveType,Reason,Status")] LeaveRequest leaverequest)
    {
        if (ModelState.IsValid)
        {
            _context.Add(leaverequest);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(leaverequest);
    }


   
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests.FindAsync(id);
        if (leaverequest == null)
        {
            return NotFound();
        }
        return View(leaverequest);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,EmployeeId,Employee,StartDate,EndDate,LeaveType,Reason,Status")] LeaveRequest leaverequest)
    {
        if (id != leaverequest.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(leaverequest);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LeaveRequestExists(leaverequest.Id))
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
        return View(leaverequest);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var leaverequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(m => m.Id == id);
        if (leaverequest == null)
        {
            return NotFound();
        }

        return View(leaverequest);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var leaverequest = await _context.LeaveRequests.FindAsync(id);
        if (leaverequest != null)
        {
            _context.LeaveRequests.Remove(leaverequest);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var leaveRequest = await _context.LeaveRequests.FindAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        leaveRequest.Status = LeaveStatus.Approved;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var leaveRequest = await _context.LeaveRequests.FindAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        leaveRequest.Status = LeaveStatus.Rejected;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    private bool LeaveRequestExists(int? id)
    {
        return _context.LeaveRequests.Any(e => e.Id == id);
    }

    private void PopulateEmployees()
    {
        ViewData["EmployeeId"] = new SelectList(
            _context.Employees.
            Select(e => new
            {
                e.Id,
                DisplayName = e.EmployeeNumber + " - " + e.FullName
            }),
            "Id",
            "DisplayName"
    
        );
    }

}*/
