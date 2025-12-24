using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ToDoApp.Domain.Entities;
using ToDoApp.Domain.Interface;

namespace ToDoApp.Infrastructure.Interceptors
{
    public class PreventDeleteInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            var context = eventData.Context as ApplicationDbContext;
            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.Entity is not QuestionsTest && entry.Entity is not RefreshToken)
                {
                    if (entry.State == EntityState.Deleted)
                    {
                        (entry.Entity as IDelete).DeleteBy = 1;
                        (entry.Entity as IDelete).DeleteAt = DateTime.Now;
                        entry.State = EntityState.Modified; // cap nhat, ko xoa
                    }
                }
            }
            return base.SavingChanges(eventData, result);
        }
    }
}
