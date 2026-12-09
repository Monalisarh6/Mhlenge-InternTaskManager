using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternTaskManager.Models;
using InternTaskManager.Data;

public class LeaveRequestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public LeaveRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: LEAVEREQUESTS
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

    // GET: LEAVEREQUESTS/Details/5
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

    // GET: LEAVEREQUESTS/Create
    public IActionResult Create()
    {
        PopulateEmployees();
        return View();
    }

    // POST: LEAVEREQUESTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

    // GET: LEAVEREQUESTS/Edit/5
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

    // POST: LEAVEREQUESTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

    // GET: LEAVEREQUESTS/Delete/5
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

    // POST: LEAVEREQUESTS/Delete/5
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

}
