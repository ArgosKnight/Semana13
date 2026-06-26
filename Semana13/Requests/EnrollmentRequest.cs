using System.ComponentModel.DataAnnotations;

namespace Laboratorio13.Requests
{
    public class EnrollmentRequest
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}