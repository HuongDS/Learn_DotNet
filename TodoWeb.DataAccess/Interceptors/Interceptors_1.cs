using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Infrastructure.Interceptors
{
    public class Interceptors_1 : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            var context = eventData.Context as ApplicationDbContext;
            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is ICreateAt)
                    {
                        (entry.Entity as ICreateAt).CreateAt = DateTime.Now;
                    }
                    if (entry.Entity is ICreateBy)
                    {
                        (entry.Entity as ICreateBy).CreateBy = 1;
                    }
                }
                if (entry.State == EntityState.Modified)
                {
                    if (entry.Entity is IUpdateAt)
                    {
                        (entry.Entity as IUpdateAt).UpdateAt = DateTime.Now;
                    }
                    if (entry.Entity is IUpdateBy)
                    {
                        (entry.Entity as IUpdateBy).UpdateBy = 1;
                    }
                }
            }
            return base.SavingChanges(eventData, result);
        }
    }
}
