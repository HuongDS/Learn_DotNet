using System.ComponentModel.DataAnnotations.Schema;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class QuestionsTest
    {
        public int QuestionId { get; set; }
        [ForeignKey("QuestionId")]
        public Questions Questions { get; set; }
        public int TestId { get; set; }
        [ForeignKey("TestId")]
        public Test Test { get; set; }
    }
}
