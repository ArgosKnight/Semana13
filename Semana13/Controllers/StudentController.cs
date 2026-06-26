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
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Student
        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _context.Students
                .Include(s => s.Grade)
                .Select(s => new StudentResponse
                {
                    IdStudent = s.IdStudent,
                    GradeId = s.GradeId,
                    GradeName = s.Grade.Name,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email
                })
                .ToList();

            return Ok(students);
        }

        // GET: api/Student/5
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = _context.Students
                .Include(s => s.Grade)
                .Where(s => s.IdStudent == id)
                .Select(s => new StudentResponse
                {
                    IdStudent = s.IdStudent,
                    GradeId = s.GradeId,
                    GradeName = s.Grade.Name,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email
                })
                .FirstOrDefault();

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        // POST: api/Student
        [HttpPost]
        public IActionResult CreateStudent(StudentRequest request)
        {
            var student = new Student
            {
                GradeId = request.GradeId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok();
        }
    }
}