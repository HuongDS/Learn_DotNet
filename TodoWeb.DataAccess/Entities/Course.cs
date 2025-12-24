using System.ComponentModel.DataAnnotations.Schema;
using ToDoApp.Domain.Interface;
using TodoWeb.DataAccess.Entities;

namespace ToDoApp.Domain.Entities
{
    public class Course : IEntity, ICreateAt, ICreateBy, IUpdateAt, IUpdateBy, IDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public virtual ICollection<CourseStudent> CourseStudents { get; set; }

        public DateTime CreateAt { get; set; }
        public int CreateBy { get; set; }
        public DateTime UpdateAt { get; set; }
        public int UpdateBy { get; set; }
        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }
        public Status Status { get; set; }
    }

    public enum Status
    {
        NotStarted,
        InProgress,
        Finished,
        Canceled,
        Deleted
    }
}
