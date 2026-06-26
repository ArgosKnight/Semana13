using Laboratorio13.Data;
using Laboratorio13.Entities;
using Laboratorio13.Requests;
using Laboratorio13.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GradeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Grade
        [HttpGet]
        public IActionResult GetGrades()
        {
            var grades = _context.Grades
                .Where(g => !g.IsDeleted)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description
                })
                .ToList();

            return Ok(grades);
        }

        // GET: api/Grade/5
        [HttpGet("{id}")]
        public IActionResult GetGrade(int id)
        {
            var grade = _context.Grades
                .Where(g => g.IdGrade == id && !g.IsDeleted)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description
                })
                .FirstOrDefault();

            if (grade == null)
            {
                return NotFound();
            }

            return Ok(grade);
        }

        // POST: api/Grade
        [HttpPost]
        public IActionResult CreateGrade(GradeRequest request)
        {
            var grade = new Grade
            {
                Name = request.Name,
                Description = request.Description
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            return Ok();
        }

        // PUT: api/Grade/5
        [HttpPut("{id}")]
        public IActionResult UpdateGrade(int id, GradeRequest request)
        {
            var grade = _context.Grades
                .FirstOrDefault(g => g.IdGrade == id && !g.IsDeleted);

            if (grade == null)
            {
                return NotFound();
            }

            grade.Name = request.Name;
            grade.Description = request.Description;

            _context.SaveChanges();

            return Ok();
        }

        // DELETE: api/Grade/5
        [HttpDelete("{id}")]
        public IActionResult DeleteGrade(int id)
        {
            var grade = _context.Grades
                .FirstOrDefault(g => g.IdGrade == id && !g.IsDeleted);

            if (grade == null)
            {
                return NotFound();
            }

            grade.IsDeleted = true;

            _context.SaveChanges();

            return Ok();
        }
    }
}