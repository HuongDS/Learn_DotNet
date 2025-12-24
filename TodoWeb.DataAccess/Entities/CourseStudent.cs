
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class CourseStudent : ICreateAt, ICreateBy, IDelete
    {
        public int CourseId { get; set; }
        public virtual Course Course { get; set; }
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }
        public decimal Assignment { get; set; }
        public decimal Practical { get; set; }
        public decimal Final { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }

    }
}
