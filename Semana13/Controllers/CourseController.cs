using Laboratorio13.Data;
using Laboratorio13.Entities;
using Laboratorio13.Requests;
using Laboratorio13.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Course
        [HttpGet]
        public IActionResult GetCourses()
        {
            var courses = _context.Courses
                .Where(c => !c.IsDeleted)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit
                })
                .ToList();

            return Ok(courses);
        }

        // GET: api/Course/5
        [HttpGet("{id}")]
        public IActionResult GetCourse(int id)
        {
            var course = _context.Courses
                .Where(c => c.IdCourse == id && !c.IsDeleted)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit
                })
                .FirstOrDefault();

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        // POST: api/Course
        [HttpPost]
        public IActionResult CreateCourse(CourseRequest request)
        {
            var course = new Course
            {
                Name = request.Name,
                Credit = request.Credit
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok();
        }

        // PUT: api/Course/5
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, CourseRequest request)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.IdCourse == id && !c.IsDeleted);

            if (course == null)
            {
                return NotFound();
            }

            course.Name = request.Name;
            course.Credit = request.Credit;

            _context.SaveChanges();

            return Ok();
        }

        // DELETE: api/Course/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.IdCourse == id && !c.IsDeleted);

            if (course == null)
            {
                return NotFound();
            }

            course.IsDeleted = true;

            _context.SaveChanges();

            return Ok();
        }
    }
}