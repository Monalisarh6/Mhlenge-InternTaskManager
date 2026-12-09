using InternTaskManager.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternTaskManager.Models;

namespace InternTaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Get Leave request
        [HttpGet]
        public async Task<IActionResult> GetLeaveRequests()
        {
            var LeaveRequests = await _context.LeaveRequests
                 .Select(l => new
                 {
                     l.Id,
                     l.EmployeeId,
                     EmployeeName = l.Employee != null
                     ? l.Employee.FullName : null,
                     l.StartDate,
                     l.EndDate,
                     l.LeaveType,
                     l.Reason,
                     l.Status
                 })
                 .ToListAsync();

            return Ok(LeaveRequests);


        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveRequest(int id)
        {
            var leaveRequest = await _context.LeaveRequests
                .Where(l => l.Id == id)
                .Select(l => new
                {
                    l.Id,
                    l.EmployeeId,
                    EmployeeName = l.Employee != null
                    ? l.Employee.FullName + " " + l.Employee.LastName : null,
                    l.StartDate,
                    l.EndDate,
                    l.LeaveType,
                    l.Reason,
                    l.Status

                })
                .FirstOrDefaultAsync();

            if (leaveRequest == null)
            {
                return NotFound();
            }
            return Ok(leaveRequest);
        }
        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest(LeaveRequest leaveRequest)
        {
            bool employeeExists = await _context.Employees.AnyAsync
                (e => e.Id == leaveRequest.EmployeeId);

            if (!employeeExists)
            {
                return BadRequest("The employee does not exist.");
            }
            leaveRequest.Id = 0;
            leaveRequest.Status = LeaveStatus.Pending;

            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLeaveRequest), new { id = leaveRequest.Id }, leaveRequest);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLeaveRequest(int id, LeaveRequest updated)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);

            if (leaveRequest == null)
            {
                return NotFound();
            }
            bool employeeExist = await _context.Employees.AnyAsync(e => e.Id == updated.EmployeeId);

            if (!employeeExist)
            {
                return BadRequest("The employee does not exist.");
            }
            leaveRequest.EmployeeId = updated.EmployeeId;
            leaveRequest.StartDate = updated.StartDate;
            leaveRequest.EndDate = updated.EndDate;
            leaveRequest.LeaveType = updated.LeaveType;
            leaveRequest.Reason = updated.Reason;

            await _context.SaveChangesAsync();
            return NoContent();


        }
        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
            {
                return NotFound();
            }
            if (leaveRequest.Status != LeaveStatus.Pending)
            {
                return Conflict("Only pending requests can be approved or rejected.");
            }

            leaveRequest.Status = LeaveStatus.Approved;
            await _context.SaveChangesAsync();

            return Ok(leaveRequest);
        }
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);

            if (leaveRequest == null)
            {
                return NotFound();
            }
            if (leaveRequest.Status != LeaveStatus.Pending)
            {
                return Conflict("Only Pending requests can be approved or rejected.");

            }
            leaveRequest.Status = LeaveStatus.Rejected;
            await _context.SaveChangesAsync();

            return Ok(leaveRequest);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);

            if(leaveRequest == null)
            {
                return NotFound();
            }
            _context.LeaveRequests.Remove(leaveRequest);
            await _context.SaveChangesAsync();
            return Ok(leaveRequest);
        }

    }
}
