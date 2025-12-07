using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.DTOs
{
    public class CreateCourseDto
    {
        [Required, StringLength(150)]
        public string Title { get; set; } = null!;
    }
}
