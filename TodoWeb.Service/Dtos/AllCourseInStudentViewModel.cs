namespace ToDoApp.Application.Dtos
{
    public class AllCourseInStudentViewModel
    {
        public int SID { get; set; }
        public string StudentName { get; set; }
        public IEnumerable<CourseViewModel> Courses { get; set; }
    }
}
