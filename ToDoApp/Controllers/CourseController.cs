using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.ActionFilters;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    //[ServiceFilter(typeof(LogFilter))]
    [TypeFilter(typeof(LogFilter), Arguments = [LogLevel.Warning])]
    //[TypeFilter(typeof(AuthorizationFilter), Arguments = ["Admin, Student"])]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(ICourseService courseService, ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [TypeFilter(typeof(CacheFilter), Arguments = [60])]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            _logger.LogInformation("Get Course Id " + id);
            if (id == 10)
            {
                _logger.LogWarning("Warninggg: " + id);
            }
            if (id <= 0)
            {
                _logger.LogError("Error: " + id);
                throw new Exception("Error: Id can not be less than 0");
            }
            var course = await _courseService.Get(id);

            if (course == null || !course.Any())
            {
                _logger.LogWarning($"Course with id: {id} not found");
                return NotFound();
            }

            return Ok(course.Single());
        }

        [HttpPost]
        public async Task<CourseViewModel> Post(CourseCreateModel data)
        {
            return await _courseService.Post(data);
        }

        [HttpPut]
        public async Task<CourseViewModel> Update(CourseUpdateModel data)
        {
            return await _courseService.Update(data);
        }

        [HttpDelete]
        public Task<CourseViewModel> Delete(int id)
        {
            return _courseService.Delete(id);
        }

    }
}
