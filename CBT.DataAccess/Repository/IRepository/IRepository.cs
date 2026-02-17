using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CBT.DataAccess.Repository.IRepository
{
    using System.Linq.Expressions;

    public interface IRepository<T> where T : class
    {
        T GetFirstOrDefault(
            Expression<Func<T, bool>> filter,
            string? includeProperties = null
        );

        IEnumerable<T> GetAll(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string? includeProperties = null,
            int? pageNumber = null,
            int? pageSize = null
        );

        void Add(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }

}
