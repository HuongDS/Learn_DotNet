using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet]
        public IEnumerable<QuestionViewModel> GetQuestions(int? id)
        {
            return _questionService.GetQuestions(id);
        }

        [HttpPost]
        public QuestionViewModel Post(QuestionCreateModel data)
        {
            return _questionService.Post(data);
        }

        [HttpPut]
        public QuestionViewModel Update(QuestionUpdateModel data)
        {
            return _questionService.Update(data);
        }

        [HttpDelete]
        public QuestionViewModel Delete(int id)
        {
            return _questionService.Delete(id);
        }

        [HttpGet("key")]
        public List<QuestionViewModel> GetQuestionsByKey(string key)
        {
            return _questionService.GetQuestionsByKey(key);
        }

        [HttpGet("{pageIndex}/{pageSize}")]
        public List<QuestionViewModel> GetQuestionWithPagination(int pageIndex, int pageSize)
        {
            return _questionService.GetQuestionWithPagination(pageIndex, pageSize);
        }
    }
}
