namespace ToDoApp.Application.Dtos
{
    public class StudentDetailsViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public SchoolViewModel School { get; set; }

        public IEnumerable<MarkOfCourseViewModel> Courses { get; set; }

    }
}
