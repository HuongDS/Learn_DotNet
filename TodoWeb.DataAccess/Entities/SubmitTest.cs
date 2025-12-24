using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class SubmitTest : IDelete
    {
        [Key]
        public int Id { get; set; }

        public int TestId { get; set; }
        public Test Test { get; set; }
        public int StudentId { get; set; }
        public int NumberOfCorrectAnswer { get; set; }
        public DateTime SubmitAt { get; set; }
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }
    }
}
