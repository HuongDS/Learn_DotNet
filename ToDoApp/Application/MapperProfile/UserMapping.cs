using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.MapperProfile
{
    public class UserMapping : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.EmailAddress).IsRequired();
            builder.Property(x => x.PassWord).IsRequired();

            //builder.Property(x => x.Role)
            //    .HasConversion(
            //    codeDatabase => (int)codeToDatabase,
            //    databaseToCode => (Role)databaseToCode
            //    )
        }
    }
}
