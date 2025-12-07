using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context) => _context = context;

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students
                .Select(s => new StudentDto { Id = s.Id, Name = s.Name })
                .ToListAsync();
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var s = await _context.Students.FindAsync(id);
            if (s == null) return NotFound();
            return Ok(new StudentDto { Id = s.Id, Name = s.Name });
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> AddStudent(CreateStudentDto dto)
        {
            var student = new Student { Name = dto.Name };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, new StudentDto { Id = student.Id, Name = student.Name });
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, CreateStudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            student.Name = dto.Name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/students/{id}/average-grade
        [HttpGet("{id}/average-grade")]
        public async Task<ActionResult<double>> GetAverageGrade(int id)
        {
            var exists = await _context.Students.AnyAsync(s => s.Id == id);
            if (!exists) return NotFound();

            var grades = await _context.Enrollments
                .Where(e => e.StudentId == id)
                .Select(e => e.Grade)
                .ToListAsync();

            if (!grades.Any()) return NotFound("No grades found for this student.");
            return Ok(Math.Round(grades.Average(), 2));
        }
    }
}
