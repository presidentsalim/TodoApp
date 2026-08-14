using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        [Display(Name = "Task Title")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; } = false;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Completed At")]
        public DateTime? CompletedAt { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Medium";

        public string PriorityBadgeClass => Priority switch
        {
            "High"   => "badge-priority-high",
            "Low"    => "badge-priority-low",
            _        => "badge-priority-medium"
        };

        public string PriorityIcon => Priority switch
        {
            "High"   => "fas fa-arrow-up",
            "Low"    => "fas fa-arrow-down",
            _        => "fas fa-minus"
        };
    }
}
