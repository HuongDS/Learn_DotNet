using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.Services;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Controllers
{
    /*
     GET, POST, PUT, DELETE
    GET: lấy dữ liệu, có Idempotency
    POST:create, dùng post để update vẫn được, nhưng có một khái niệm Idempotency, khi chạy post nhiều lần
    thì sẽ bị duplicate
    Idempotency là khi chạy 1 request nhiều lần thì cũng giống như chạy 1 lần
    PUT: dùng để update, có Idempotency
    DELETE: xóa, có Idempotency
     */
    [ApiController]
    [Route("[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ITodoService _todoService;
        private readonly IGuidGenarator _guidGenarator;
        private readonly ISingletonGenerator _singletonGenerator;
        private readonly GuidData _guidData;
        public TodoController(
            IApplicationDbContext dbContext,
            ITodoService todoService,
            IGuidGenarator guidGenarator,
            ISingletonGenerator singletonGenerator,
            GuidData guidData)
        {
            _dbContext = dbContext;
            _todoService = todoService;
            _guidGenarator = guidGenarator;
            _singletonGenerator = singletonGenerator;
            _guidData = guidData;
        }

        [HttpGet("guid")]
        public Guid[] GetGuid()
        {
            _guidData.guidGenarator = _guidGenarator;
            return
                new Guid[]
                {
                     _guidData.GetGuid(),
                    _singletonGenerator.Generate(),
                };

        }

        [HttpGet]
        public IEnumerable<TodoViewModel> Get(bool isCompleted)
        {
            // tương đương với select
            var data = _dbContext.ToDos
                .Select(x =>
                    new TodoViewModel
                    {
                        Description = x.Description,
                        IsCompleted = x.IsCompleted,
                    }
                ).Where(x => x.IsCompleted == isCompleted)
                .ToList();
            return data;
        }

        [HttpPost]
        public int Post(ToDoCreatedModel toDo)
        {
            return _todoService.Post(toDo);
        }

        [HttpPut]
        public int Put(TodoUpdateModel toDo)
        {
            var data = _dbContext.ToDos.Find(toDo.Id);
            if (data == null)
            {
                return -1;
            }
            data.Description = toDo.Description;
            data.IsCompleted = toDo.IsCompleted;

            _dbContext.SaveChanges();
            return toDo.Id;
        }

        [HttpDelete]
        public void Delete(int id)
        {
            var data = _dbContext.ToDos.Find(id); // tìm trong bộ nhớ trc, không có mới đi xuống db
            if (data == null)
            {
                return;
            }
            _dbContext.ToDos.Remove(data);
            _dbContext.SaveChanges();
        }
    }
}
