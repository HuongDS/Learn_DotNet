using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Domain.Entities
{
    [Table("Students")]
    public class Student : ICreateAt, ICreateBy, IUpdateAt, IUpdateBy, IDelete
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [MaxLength(255)]
        public string? FirstName { get; set; }

        [Column("Surname")]
        [StringLength(255)]
        public string? LastName { get; set; }
        public DateTime DateOfBirth { get; set; }

        //[MaxLength(2000)]
        //public byte[] Image { get; set; }

        //[Timestamp]
        //public byte[] RowVersion { get; set; }


        [ConcurrencyCheck]
        public decimal Balance { get; set; }

        public string Address1 { get; set; }
        public string Address2 { get; set; }

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int Age { get; set; }
        [ForeignKey("School")]
        public int SId { get; set; }
        public virtual School? School { get; set; }
        public virtual ICollection<CourseStudent> CourseStudents { get; set; }

        public DateTime CreateAt { get; set; }
        public int CreateBy { get; set; }
        public DateTime UpdateAt { get; set; }
        public int UpdateBy { get; set; }

        public DateTime DeleteAt { get; set; }
        public int DeleteBy { get; set; }
    }
}
