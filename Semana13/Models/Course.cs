using Laboratorio13.Entities;
using System.ComponentModel.DataAnnotations;

public class Course
{
    [Key]
    public int IdCourse { get; set; }

    [Required]
    [StringLength(45)]
    public string Name { get; set; }

    [Required]
    public int Credit { get; set; }

    public bool IsDeleted { get; set; } = false;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}