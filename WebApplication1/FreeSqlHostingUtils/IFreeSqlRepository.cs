using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace WebApplication1.FreeSqlHostingUtils
{
    public interface IFreeSqlRepository<T> where T : class
    {
        Task<T> GetByIdAsync(object id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(object id);
        Task<bool> DeleteRangeAsync(IEnumerable<object> ids);
        Task<IEnumerable<T>> QueryAsync(Expression<Func<T, bool>> predicate);
        Task<PagedResult<T>> GetPagedAsync(
        Expression<Func<T, bool>> predicate = null,
        int page = 1,
        int pageSize = 10,
        string orderBy = null,
        bool ascending = true);
    }

}
