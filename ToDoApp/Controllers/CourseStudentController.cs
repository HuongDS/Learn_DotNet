using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CourseStudentController : ControllerBase
    {
        private readonly ICourseStudentService _courseStudentService;

        public CourseStudentController(ICourseStudentService courseStudentService)
        {
            _courseStudentService = courseStudentService;
        }

        [HttpGet]
        public IEnumerable<CourseStudentViewModel> Get(int? id)
        {
            return _courseStudentService.Get(id);
        }

        [HttpPost]
        public AllCourseInStudentViewModel AssignStudentToCourse(AssignStudentToCourseModel data)
        {
            return _courseStudentService.AssignStudentToCourse(data);
        }

        [HttpPut]
        public MarkOfCourseStudentViewModel UpdateMark(int cID, int sID, UpdateMarkModel data)
        {
            return _courseStudentService.UpdateMark(cID, sID, data);
        }
    }
}
