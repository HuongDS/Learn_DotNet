using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using ToDoApp.Infrastructure;
using TodoWeb.DataAccess.Entities;

namespace TodoWeb.DataAccess.Repositories
{
    public class CacheRepository<T> : IGenericRepository<T> where T : class, IEntity
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IGenericRepository<T> _decoratee;

        public CacheRepository(ApplicationDbContext dbContext, IGenericRepository<T> decoratee, IMemoryCache memoryCache)
        {
            this._memoryCache = memoryCache;
            this._decoratee = decoratee;
        }

        private static string GetCacheKey(int entityId)
        {
            return $"{typeof(T).FullName}_{entityId}";
        }

        public async Task<int> AddAsync(T entity)
        {
            // preprocessing logic
            var cacheKey = GetCacheKey(entity.Id);
            _memoryCache.Set(cacheKey, entity);
            return await _decoratee.AddAsync(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            _memoryCache.Remove(GetCacheKey(id));
            return await _decoratee.DeleteAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(int? entityId, Expression<Func<T, object>>? include = null)
        {
            var cacheKey = entityId.HasValue ? GetCacheKey(entityId.Value) : $"{typeof(T).FullName}_All";
            return await _memoryCache.GetOrCreateAsync(cacheKey, async cacheEntry =>
             {
                 cacheEntry.SlidingExpiration = TimeSpan.FromSeconds(30);
                 return await _decoratee.GetAllAsync(entityId, include);
             }) ?? Enumerable.Empty<T>();
        }

        public async Task<T?> GetByIdAsync(int entityId)
        {
            var cacheKey = GetCacheKey(entityId);
            return await _memoryCache.GetOrCreateAsync(cacheKey, async cacheEntry =>
            {
                cacheEntry.SlidingExpiration = TimeSpan.FromSeconds(30);
                return await _decoratee.GetByIdAsync(entityId);
            });
        }

        public async Task<int> UpdateAsync(T entity)
        {
            _memoryCache.Remove(GetCacheKey(entity.Id));
            _memoryCache.Set(GetCacheKey(entity.Id), entity);
            return await _decoratee.UpdateAsync(entity);
        }
    }
}
