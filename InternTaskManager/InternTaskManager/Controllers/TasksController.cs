using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternTaskManager.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
   
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }
        //Get Tasks/Create
        public async Task<IActionResult> Index()
        {
           
           var tasks = await _context.TaskItems.OrderBy(t => t.DueDate).ToListAsync();
       
            return View(tasks);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var task = await _context.TaskItems.FirstOrDefaultAsync(task => task.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        //create form where user create tasks
        public IActionResult Create()
        {
            return View();
        }

        //Post tasks(answers to the POST Action)

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (!ModelState.IsValid)
            {
                return View(task);
            }

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {

                return NotFound();
            }

            var task = await _context.TaskItems.FindAsync(id);

            if(task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        //(answers to the POST Action)
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(task);
            }
            _context.TaskItems.Update(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        { 
            /*if(id == null)
            {
                return NotFound();
            }*/

            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }


        //(answers to the POST Action)
        [HttpPost, ActionName("Delete")]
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, TaskItemStatus status)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            task.Status = status;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
