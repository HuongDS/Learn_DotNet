using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ITestService _testService;
        public TestController(ITestService testService)
        {
            _testService = testService;
        }

        [HttpGet("course/{CourseId}")]
        public FullTestViewModel ViewFullTest(int CourseId)
        {
            return _testService.ViewFullTest(CourseId);
        }

        [HttpGet("test/{TestId}")]
        public FullTestViewModel ViewFullTest2(int TestId)
        {
            return _testService.ViewFullTest2(TestId);
        }

        [HttpPost]
        public TestViewModel CreateNewTest(CreateTestModel data)
        {
            return _testService.CreateNewTest(data);
        }

        [HttpPut]
        public FullTestViewModel UpdateTest(UpdateTestModel data)
        {
            return _testService.UpdateTest(data);
        }
    }
}
