namespace ToDoApp.Application.Dtos
{
    public class ViewScore
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int NumberOfCorrectAnswer { get; set; }
        public decimal Score { get; set; }
    }
}
