
using System.ComponentModel.DataAnnotations;

namespace InternTaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(100, ErrorMessage = "The title cannot be longer than 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "The description cannot be longer than 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please choose a due date.")]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;

        // Employee assigned to this task
        public int? EmployeeId { get; set; }

        
        public Employee? Employee { get; set; }
    }
}
