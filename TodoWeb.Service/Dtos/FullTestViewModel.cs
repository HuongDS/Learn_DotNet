using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.Dtos
{
    public class FullTestViewModel
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public IEnumerable<QuestionViewModel> Questions { get; set; }

    }
}
