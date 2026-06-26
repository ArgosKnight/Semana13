using System.ComponentModel.DataAnnotations;

namespace Laboratorio13.Requests
{
    public class StudentRequest
    {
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
        [EmailAddress]
        public string Email { get; set; }
    }
}