using System.Collections;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("{id}")]
        public StudentCourseViewModel GetStudentDetails(int id)
        {
            return _studentService.GetStudentDetails(id);
        }

        [HttpGet("{schoolId}")]
        public IEnumerable<StudentViewModel> GetStudents(int? schoolId)
        {
            return _studentService.GetStudents(schoolId);
        }

        [HttpGet]
        public IEnumerable<StudentViewModel> GetStudents()
        {
            return _studentService.GetStudents();
        }

        [HttpPost]
        public IActionResult Post(StudentCreatedModel studentCreateModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(_studentService.Post(studentCreateModel));
        }

        [HttpPut]
        public StudentViewModel Put(StudentUpdateModel data)
        {
            return _studentService.Update(data);
        }

        [HttpDelete]
        public Student Delete(int stuId)
        {
            return _studentService.Delete(stuId);
        }

        [HttpGet("FullDetails/{iD}")]
        public StudentDetailsViewModel GetFullDetailsOfStudent(int iD)
        {
            return _studentService.GetFullDetailsOfStudent(iD);
        }

        [HttpGet("GetAvg/{id}")]
        public AvgMarkOfStudentViewModel GetAvgMarkOfStudent(int id)
        {
            return _studentService.GetAvgMarkOfStudent(id);
        }

        [HttpGet("key")]
        public List<StudentViewModel> GetStudentsByKey(string key)
        {
            return _studentService.GetStudentsByKey(key);
        }

        [HttpGet("{sortBy}/{pageIndex}/{pageSize}")]
        public List<StudentViewModel> GetStudentsWithPagination(string sortBy, int pageIndex, int pageSize)
        {
            return _studentService.GetStudentsWithPagination(sortBy, pageIndex, pageSize);
        }
    }
}
