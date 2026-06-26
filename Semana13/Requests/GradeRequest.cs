using System.ComponentModel.DataAnnotations;

namespace Laboratorio13.Requests
{
    public class GradeRequest
    {
        [Required]
        [StringLength(45)]
        public string Name { get; set; }

        [Required]
        [StringLength(45)]
        public string Description { get; set; }
    }
}