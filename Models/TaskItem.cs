using System.ComponentModel.DataAnnotations;

namespace TodoApp.Mvc.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlıq mütləqdir")]
    [StringLength(150)]
    [Display(Name = "Başlıq")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Təsvir")]
    public string? Description { get; set; }

    [Display(Name = "Prioritet")]
    public PriorityLevel Priority { get; set; } = PriorityLevel.Orta;

    [Display(Name = "Tamamlanıb")]
    public bool IsCompleted { get; set; }

    [Display(Name = "Yaradılma tarixi")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum PriorityLevel
{
    Aşağı,
    Orta,
    Yüksək
}