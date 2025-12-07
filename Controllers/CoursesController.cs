using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CoursesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
        {
            var courses = await _context.Courses
                .Select(c => new CourseDto { Id = c.Id, Title = c.Title })
                .ToListAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourse(int id)
        {
            var c = await _context.Courses.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(new CourseDto { Id = c.Id, Title = c.Title });
        }

        [HttpPost]
        public async Task<ActionResult<CourseDto>> AddCourse(CreateCourseDto dto)
        {
            var course = new Course { Title = dto.Title };
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, new CourseDto { Id = course.Id, Title = course.Title });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, CreateCourseDto dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            course.Title = dto.Title;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/courses/{id}/students
        [HttpGet("{id}/students")]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudentsInCourse(int id)
        {
            var exists = await _context.Courses.AnyAsync(c => c.Id == id);
            if (!exists) return NotFound();

            var students = await _context.Enrollments
                .Where(e => e.CourseId == id)
                .Include(e => e.Student)
                .Select(e => new StudentDto { Id = e.Student.Id, Name = e.Student.Name })
                .ToListAsync();

            return Ok(students);
        }
    }
}
