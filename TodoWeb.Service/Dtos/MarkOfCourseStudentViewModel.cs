namespace ToDoApp.Application.Dtos
{
    public class MarkOfCourseStudentViewModel
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public int StuID { get; set; }
        public string StuName { get; set; }
        public decimal Assign { get; set; }
        public decimal Final { get; set; }
        public decimal Practical { get; set; }

    }
}
