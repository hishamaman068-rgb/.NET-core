using Microsoft.AspNetCore.Mvc;

using StudentApi.Services;
using WebApplication1.Models.StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_studentService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _studentService.GetById(id);

            if (student == null)
            {
                return NotFound("Student Not Found");
            }

            return Ok(student);
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            _studentService.Add(student);

            return Ok("Student Added Successfully");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var data = _studentService.GetById(id);

            if (data == null)
            {
                return NotFound("Student Not Found");
            }

            _studentService.Update(id, student);

            return Ok("Student Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = _studentService.GetById(id);

            if (data == null)
            {
                return NotFound("Student Not Found");
            }

            _studentService.Delete(id);

            return Ok("Student Deleted Successfully");
        }
    }
}
