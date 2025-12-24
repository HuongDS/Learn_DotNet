using System.ComponentModel.DataAnnotations;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class Questions : IDelete
    {
        [Key]
        public int Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public ICollection<QuestionsTest> QuestionsTest { get; set; }
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }

    }
}
