using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.DTOs
{
    public class CreateStudentDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;
    }
}
