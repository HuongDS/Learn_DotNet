using System.Text.Json;
using Azure.Core.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure.Interceptors;

namespace ToDoApp.Infrastructure
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<School> School { get; set; }
        public DbSet<CourseStudent> CourseStudent { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<Questions> Questions { get; set; }
        public DbSet<Test> Test { get; set; }

        public DbSet<QuestionsTest> QuestionsTests { get; set; }

        public DbSet<SubmitTest> SubmitTest { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        /**/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseLazyLoadingProxies();
            //optionsBuilder.UseSqlServer("Server=DESKTOP-E3QA9NI\\SQLEXPRESS" +
            //    ";Database=ToDo;Trusted_Connection=True;TrustServerCertificate=True");
            optionsBuilder.AddInterceptors(new SqlQueryLoggingInterceptor(),
                                            new Interceptors_1(),
                                            new PreventDeleteInterceptor(),
                                            new AuditLogInterceptor());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .Property(x => x.Age)
                .HasComputedColumnSql("DATEDIFF(YEAR, DateOfBirth, GETDATE())");

            modelBuilder.Entity<Student>()
                .HasMany(student => student.CourseStudents)
                .WithOne(courseStudent => courseStudent.Student)
                .HasForeignKey(courseStudent => courseStudent.StudentId);

            modelBuilder.Entity<Course>()
                .HasMany(course => course.CourseStudents)
                .WithOne(courseStudent => courseStudent.Course)
                .HasForeignKey(courseStudent => courseStudent.CourseId);

            modelBuilder.Entity<CourseStudent>()
                .HasKey(courseStudent => new { courseStudent.CourseId, courseStudent.StudentId });

            //modelBuilder.ApplyConfiguration(new CourseMapping());


            modelBuilder.Entity<QuestionsTest>()
                .HasKey(questionTest => new { questionTest.QuestionId, questionTest.TestId });

            modelBuilder.Entity<SubmitTest>()
                .HasOne(st => st.Test)
                .WithMany()
                .HasForeignKey(st => st.TestId);

            //modelBuilder.ApplyConfiguration(new UserMapping());

            modelBuilder.Entity<RefreshToken>().ToTable("RefreshToken");

            base.OnModelCreating(modelBuilder);
        }

        public int SaveChanges()
        {
            //var auditLogs = new List<AuditLog>();
            //foreach (var entity in ChangeTracker.Entries())
            //{
            //    var log = new AuditLog
            //    {
            //        EntityName = entity.Entity.GetType().Name,
            //        CreatedAt = DateTime.Now,
            //        Action = entity.State.ToString(),

            //    };
            //    if (entity.State == EntityState.Added)
            //    {
            //        log.NewValue = JsonSerializer.Serialize(entity.CurrentValues.ToObject());
            //    }
            //    if (entity.State == EntityState.Modified)
            //    {
            //        log.OldValue = JsonSerializer.Serialize(entity.OriginalValues.ToObject());
            //        log.NewValue = JsonSerializer.Serialize(entity.CurrentValues.ToObject());
            //    }
            //    if (entity.State == EntityState.Deleted)
            //    {
            //        log.OldValue = JsonSerializer.Serialize(entity.OriginalValues.ToObject());
            //    }
            //    auditLogs.Add(log);
            //}
            //AuditLog.AddRange(auditLogs); // add 1 lan nhieu cai
            return base.SaveChanges();
        }

        public EntityEntry<T> Entry<T>(T entity) where T : class
        {
            return base.Entry(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
    }
}
