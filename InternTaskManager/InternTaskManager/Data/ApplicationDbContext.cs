using InternTaskManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace InternTaskManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            builder.Entity<Employee>()
                .HasIndex(e => e.EmployeeNumber)
                .IsUnique();


            builder.Entity<Employee>()
                .HasMany(e => e.LeaveRequests)
                .WithOne(l => l.Employee)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<LeaveRequest>()
                .Property(l => l.LeaveType)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Entity<LeaveRequest>()
                .Property(l => l.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Entity<Employee>()
              .HasOne<IdentityUser>()
              .WithMany()
              .HasForeignKey(e => e.IdentityUserId)
              .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<TaskItem>()
              .HasOne(t => t.Employee)
              .WithMany()
              .HasForeignKey(t => t.EmployeeId)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
