using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EnrollmentsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetEnrollments()
        {
            var list = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    Grade = e.Grade
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EnrollmentDto>> GetEnrollment(int id)
        {
            var e = await _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null) return NotFound();

            return Ok(new EnrollmentDto
            {
                Id = e.Id,
                StudentId = e.StudentId,
                StudentName = e.Student.Name,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                Grade = e.Grade
            });
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentDto>> EnrollStudent(CreateEnrollmentDto dto)
        {
            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null) return BadRequest("Student not found");

            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null) return BadRequest("Course not found");

            var existing = await _context.Enrollments
                .AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId);
            if (existing) return Conflict("Student is already enrolled in this course.");

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Grade = dto.Grade
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            var result = new EnrollmentDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                StudentName = student.Name,
                CourseId = enrollment.CourseId,
                CourseTitle = course.Title,
                Grade = enrollment.Grade
            };

            return CreatedAtAction(nameof(GetEnrollment), new { id = enrollment.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, CreateEnrollmentDto dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();

            if (!await _context.Students.AnyAsync(s => s.Id == dto.StudentId)) return BadRequest("Student not found");
            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId)) return BadRequest("Course not found");

            enrollment.StudentId = dto.StudentId;
            enrollment.CourseId = dto.CourseId;
            enrollment.Grade = dto.Grade;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/enrollments/average - average grade per student across all students
        [HttpGet("average")]
        public async Task<ActionResult<IEnumerable<object>>> GetAverageGrades()
        {
            var averages = await _context.Enrollments
                .GroupBy(e => e.StudentId)
                .Select(g => new
                {
                    StudentId = g.Key,
                    AverageGrade = Math.Round(g.Average(e => e.Grade), 2)
                })
                .ToListAsync();

            return Ok(averages);
        }
    }
}
