using Laboratorio13.Data;
using Laboratorio13.Entities;
using Laboratorio13.Requests;
using Laboratorio13.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Enrollment
        [HttpGet]
        public IActionResult GetEnrollments()
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentResponse
                {
                    IdEnrollment = e.IdEnrollment,
                    StudentId = e.StudentId,
                    StudentName = e.Student.FirstName + " " + e.Student.LastName,
                    CourseId = e.CourseId,
                    CourseName = e.Course.Name,
                    Date = e.Date
                })
                .ToList();

            return Ok(enrollments);
        }

        // GET: api/Enrollment/5
        [HttpGet("{id}")]
        public IActionResult GetEnrollment(int id)
        {
            var enrollment = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.IdEnrollment == id)
                .Select(e => new EnrollmentResponse
                {
                    IdEnrollment = e.IdEnrollment,
                    StudentId = e.StudentId,
                    StudentName = e.Student.FirstName + " " + e.Student.LastName,
                    CourseId = e.CourseId,
                    CourseName = e.Course.Name,
                    Date = e.Date
                })
                .FirstOrDefault();

            if (enrollment == null)
            {
                return NotFound();
            }

            return Ok(enrollment);
        }

        // POST: api/Enrollment
        [HttpPost]
        public IActionResult CreateEnrollment(EnrollmentRequest request)
        {
            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                Date = request.Date
            };

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return Ok();
        }
    }
}