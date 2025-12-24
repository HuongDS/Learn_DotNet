using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Infrastructure
{
    public interface IApplicationDbContext
    {
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<CourseStudent> CourseStudent { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<School> School { get; set; }
        public DbSet<Questions> Questions { get; set; }
        public DbSet<Test> Test { get; set; }
        public DbSet<QuestionsTest> QuestionsTests { get; set; }

        public DbSet<SubmitTest> SubmitTest { get; set; }

        public EntityEntry<T> Entry<T>(T entity) where T : class;

        public int SaveChanges();
        public Task<int> SaveChangesAsync();
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
