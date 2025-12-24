using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.Dtos
{
    public class CourseStudentViewModel
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public IEnumerable<StudentViewModel> Student { get; set; }
    }
}
