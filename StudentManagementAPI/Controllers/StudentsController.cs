using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentRepository _repository;

        public StudentsController(StudentRepository repository)
        {
            _repository = repository;
        }

        // GET all students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var students = _repository.GetAllStudents();
            return Ok(students);
        }

        // GET student by roll number
        [HttpGet("by-rollno/{rollNo}")]
        public IActionResult GetByRollNo(string rollNo)
        {
            var student = _repository.GetStudentByRollNo(rollNo);

            if (student == null)
                return NotFound("No student found");

            return Ok(student);
        }

        // POST add a student
        [HttpPost]
        public IActionResult AddStudent([FromForm] Student student)
        {
            _repository.AddStudent(student);
            return Ok("Student added successfully");
        }

        // DELETE student by roll number
        [HttpDelete("{rollNo}")]
        public IActionResult DeleteByRollNo(string rollNo)
        {
            var existing = _repository.GetStudentByRollNo(rollNo);

            if (existing == null)
                return NotFound("Student not found");

            bool deleted = _repository.DeleteStudentByRollNo(rollNo);

            if (!deleted)
                return BadRequest("Delete failed");

            return Ok("Student deleted successfully");
        }

        // PUT update student by roll number
        [HttpPut("{rollNo}")]
        public IActionResult UpdateByRollNo(string rollNo, [FromBody] Student student)
        {
            var existing = _repository.GetStudentByRollNo(rollNo);

            if (existing == null)
                return NotFound("No student found with this RollNo");

            bool updated = _repository.UpdateByRollNo(rollNo, student);

            if (!updated)
                return BadRequest("Update failed");

            return Ok("Student updated successfully");
        }
    }
}