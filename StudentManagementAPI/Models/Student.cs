using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string RollNo { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? Department { get; set; }

        public int Semester { get; set; }
    }
}