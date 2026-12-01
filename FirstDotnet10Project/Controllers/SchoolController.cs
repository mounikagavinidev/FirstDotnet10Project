using FirstDotnet10Project.Repositories;
using FirstDotnet10Project.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstDotnet10Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public SchoolController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet("GetAllStudents")]
        public IActionResult GetAllStudents()
        {
            var students = _studentRepository.GetAllStudents();
            return Ok(students);
        }
        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody] StudentDto student)
        {
            var result = _studentRepository.AddStudent(student);
            return Ok(result);
        }
        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] StudentDtoUpdate student)
        {
            var result = _studentRepository.UpdateStudent(student);
            return Ok(result);
        }
        [HttpDelete("DeleteStudent/{studentId}")]
        public IActionResult DeleteStudent(int studentId)
        {
            var result = _studentRepository.DeleteStudent(studentId);
            return Ok(result);
        }
    }
}