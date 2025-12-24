namespace ToDoApp.Application.Dtos
{
    public class MarkOfCourseViewModel
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public Dictionary<string, decimal> Marks { get; set; }
    }
}
