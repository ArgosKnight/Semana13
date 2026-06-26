using Laboratorio13.Entities;
using System.ComponentModel.DataAnnotations;

public class Grade
{
    [Key]
    public int IdGrade { get; set; }

    [Required]
    [StringLength(45)]
    public string Name { get; set; }

    [Required]
    [StringLength(45)]
    public string Description { get; set; }

    public bool IsDeleted { get; set; } = false;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}