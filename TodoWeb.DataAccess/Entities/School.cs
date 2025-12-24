using System.ComponentModel.DataAnnotations;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    public class School : ICreateAt, ICreateBy, IUpdateAt, IUpdateBy, IDelete
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public virtual ICollection<Student> Students { get; set; }

        public DateTime CreateAt { get; set; }
        public int CreateBy { get; set; }
        public DateTime UpdateAt { get; set; }
        public int UpdateBy { get; set; }

        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }

    }
}
