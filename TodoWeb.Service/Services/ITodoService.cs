//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Application.Dtos;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;

namespace ToDoApp.Application.Services
{
    public interface ITodoService
    {
        int Post(ToDoCreatedModel toDo);
        Guid Generate();
    }

    public class TodoService : ITodoService
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IGuidGenarator _genaratorGenerator;

        public TodoService(IApplicationDbContext dbContext, IGuidGenarator guidGenarator)
        {
            _dbContext = dbContext;
            _genaratorGenerator = guidGenarator;
        }

        public int Post(ToDoCreatedModel toDo)
        {
            var data = new ToDo
            {
                Description = toDo.Description,
            };
            _dbContext.ToDos.Add(data);
            _dbContext.SaveChanges();
            return data.Id;
        }

        Guid ITodoService.Generate()
        {
            throw new NotImplementedException();
        }
    }
}
