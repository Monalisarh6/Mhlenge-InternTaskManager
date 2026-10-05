using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


namespace InternTaskManager.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TaskController(ApplicationDbContext context)
        {
            _context = context;
        }
        //Get Tasks/Create
        public async Task<IActionResult> Index()
        {
           
           var tasks = await _context.TaskItems.OrderBy(t => t.DueDate).ToListAsync();
       
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }
        //Post tasks

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create1(TaskItem task)
        {
            if (!ModelState.IsValid)
            {
                return View(task);
            }

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
