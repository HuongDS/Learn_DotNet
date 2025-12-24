using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubmitTestController : ControllerBase
    {
        private readonly ISubmitService _submitService;

        public SubmitTestController(ISubmitService submitService)
        {
            _submitService = submitService;
        }

        [HttpPost]
        public ViewScore Submit(TestSubmitModel data)
        {
            return _submitService.Submit(data);
        }
    }
}
