namespace ToDoApp.Application.Dtos
{
    public class UpdateTestModel
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public HashSet<int> Questions { get; set; }
    }
}
