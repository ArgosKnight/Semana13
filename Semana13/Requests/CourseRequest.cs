using System.ComponentModel.DataAnnotations;

namespace Laboratorio13.Requests
{
    public class CourseRequest
    {
        [Required]
        [StringLength(45)]
        public string Name { get; set; }

        [Required]
        public int Credit { get; set; }
    }
}