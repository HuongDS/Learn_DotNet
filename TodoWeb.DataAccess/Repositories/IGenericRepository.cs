using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TodoWeb.DataAccess.Entities;

namespace TodoWeb.DataAccess.Repositories
{
    public interface IGenericRepository<T> where T : IEntity
    {
        Task<int> AddAsync(T entity);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<T>> GetAllAsync(int? id, Expression<Func<T, object>> include = null);
        Task<T?> GetByIdAsync(int entityId);
        Task<int> UpdateAsync(T entity);
    }
}
