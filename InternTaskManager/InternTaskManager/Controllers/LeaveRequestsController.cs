using InternTaskManager.Data;
using InternTaskManager.Models;
using InternTaskManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternTaskManager.Controllers
{
    [Authorize]
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly LeaveService _leaveService;          

        
        public LeaveRequestsController(ApplicationDbContext context, LeaveService leaveService)
        {
            _context = context;
            _leaveService = leaveService;
        }

        // USER: see my own requests
        [Authorize(Roles = DbSeeder.UserRole)]
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //ViewBag.Balances = _leaveService.GetBalancesForUser(userId!, DateTime.Today.Year);
            var mine = await _context.LeaveRequests
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedOn)
                .ToListAsync();
            return View(mine);
        }

        // USER: show the form
        [Authorize(Roles = DbSeeder.UserRole)]
        public IActionResult Create()
        {
            LoadLeaveTypes();
            return View();
        }

        // USER: save the request
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.UserRole)]
        public async Task<IActionResult> Create(
            [Bind("LeaveTypeId,StartDate,EndDate,Reason")] LeaveRequest request)
        {
            ModelState.Remove(nameof(LeaveRequest.UserId));
            ModelState.Remove(nameof(LeaveRequest.User));


        

            if (!ModelState.IsValid)
            {
                LoadLeaveTypes();                       
                return View(request);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // NEW: ask LeaveService if this request is allowed
            LeaveCheckResult check = _leaveService.CheckRequest(
                userId,
                request.LeaveTypeId ?? 0,
                request.StartDate,
                request.EndDate);

            if (!check.IsValid)
            {
                foreach (string error in check.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                LoadLeaveTypes();
                return View(request);
            }

            request.WorkingDays = check.WorkingDays;    
            request.UserId = userId;
            request.Status = LeaveStatus.Pending;
            request.CreatedOn = DateTime.UtcNow;

            _context.LeaveRequests.Add(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyRequests));
        }   

        // ADMIN: list pending requests
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Pending()
        {
            var pending = await _context.LeaveRequests
                .Include(l => l.User)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderBy(l => l.CreatedOn)
                .ToListAsync();
            return View(pending);
        }

        // ADMIN: approve or reject
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole)]
        public async Task<IActionResult> Decide(int id, bool approve, string? decisionReason)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request == null) return NotFound();

            if (request.Status != LeaveStatus.Pending)
                return BadRequest("This request was already decided.");

            if (!approve && string.IsNullOrWhiteSpace(decisionReason))
            {
                TempData["Error"] = "A reason is required when rejecting a request.";
                return RedirectToAction(nameof(Pending));
            }

            request.Status = approve ? LeaveStatus.Approved : LeaveStatus.Rejected;
            request.DecisionReason = decisionReason?.Trim();
            request.DecidedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            request.DecidedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Pending));
        }

        // Fills the leave type dropdown
        private void LoadLeaveTypes()
        {
            ViewBag.LeaveTypes = new SelectList(
                _context.LeaveTypes.Where(t => t.IsActive).ToList(),
                "Id",
                "Name");
        }
    }
}