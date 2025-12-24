using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class Test : IDelete
    {
        public int Id { get; set; }
        public Course Course { get; set; }
        public ICollection<QuestionsTest> QuestionsTest { get; set; }
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }
    }
}
