using InternTaskManager.Models;
using Microsoft.EntityFrameworkCore;
namespace InternTaskManager.Data
{
    public class ApplicationDbContext: DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<TaskItem> TaskItems { get; set; }
    }
}
