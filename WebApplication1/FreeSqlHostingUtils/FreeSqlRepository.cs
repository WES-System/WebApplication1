using FreeSqlHostingUtils;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace WebApplication1.FreeSqlHostingUtils
{
    public class FreeSqlRepository<T> : IFreeSqlRepository<T> where T : class
    {
        private readonly IFreeSql _fsql;
        private readonly ILogger<FreeSqlRepository<T>> _logger;

        public FreeSqlRepository(IFreeSql fsql, ILogger<FreeSqlRepository<T>> logger)
        {
            _fsql = fsql;
            _logger = logger;
        }

        public async Task<T> GetByIdAsync(object id)
        {
            try
            {
                return await _fsql.Select<T>().WhereDynamic(id).FirstAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢失敗 - {EntityType} ID={Id}", typeof(T).Name, id);
                throw;
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _fsql.Select<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> QueryAsync(Expression<Func<T, bool>> predicate)
        {
            return await _fsql.Select<T>().Where(predicate).ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            return await _fsql.Insert(entity).ExecuteIdentityAsync() > 0 ? entity : null;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            var list = entities.ToList();
            var result = await _fsql.Insert(list).ExecuteAffrowsAsync();
            return result > 0 ? list : Enumerable.Empty<T>();
        }

        public async Task<T> UpdateAsync(T entity)
        {
            var affrows = await _fsql.Update<T>().SetSource(entity).ExecuteAffrowsAsync();
            return affrows > 0 ? entity : null;
        }

        public async Task<bool> DeleteAsync(object id)
        {
            var affrows = await _fsql.Delete<T>().WhereDynamic(id).ExecuteAffrowsAsync();
            return affrows > 0;
        }

        public async Task<bool> DeleteRangeAsync(IEnumerable<object> ids)
        {
            var affrows = await _fsql.Delete<T>().WhereDynamic(ids).ExecuteAffrowsAsync();
            return affrows == ids.Count();
        }

        public async Task<PagedResult<T>> GetPagedAsync(
            Expression<Func<T, bool>> predicate = null,
            int page = 1,
            int pageSize = 10,
            string orderBy = null,
            bool ascending = true)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; 

            var select = _fsql.Select<T>();

            if (predicate != null)
                select = select.Where(predicate);

            var totalCount = await select.CountAsync();

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                var orderColumn = typeof(T).GetProperty(orderBy);
                if (orderColumn != null)
                    select = select.OrderBy($"{orderBy}");
            }
            else
            {
                // 默認按 Id 排序（需有主鍵）
                select = select.OrderBy("Id");
            }

            var items = await select
                .Page(page, pageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = Convert.ToInt32(totalCount),
                Items = items
            };
        }
    }
}
