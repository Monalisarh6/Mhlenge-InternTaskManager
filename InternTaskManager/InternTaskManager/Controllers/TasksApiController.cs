using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternTaskManager.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    
    public class TasksApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TasksApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            var tasks = await _context.TaskItems.AsNoTracking().OrderBy(t => t.DueDate).ToListAsync();
            return Ok(tasks);
        }
    }
}
