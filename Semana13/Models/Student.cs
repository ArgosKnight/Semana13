using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio13.Entities
{
    public class Student
    {
        [Key]
        public int IdStudent { get; set; }

        [Required]
        public int GradeId { get; set; }

        [Required]
        [StringLength(45)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(45)]
        public string LastName { get; set; }

        [Required]
        [StringLength(45)]
        public string Phone { get; set; }

        [Required]
        [StringLength(45)]
        public string Email { get; set; }

        // Relaciones

        [ForeignKey(nameof(GradeId))]
        public Grade Grade { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}