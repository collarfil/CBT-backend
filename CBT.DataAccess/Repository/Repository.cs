using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CBT.DataAccess.Repository.IRepository;
using CBTWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace CBT.DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly CBTAppDbContext _db;
        internal DbSet<T> dbSet;

        public Repository(CBTAppDbContext db)
        {
            _db = db;
            dbSet = _db.Set<T>();
        }

        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public IEnumerable<T> GetAll(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string? includeProperties = null,
            int? pageNumber = null,
            int? pageSize = null
        )
        {
            IQueryable<T> query = dbSet;

            // 🔹 Filtering / Search
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // 🔹 Navigation properties
            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProp in includeProperties
                         .Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            // 🔹 Sorting
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            // 🔹 Pagination
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                int skip = (pageNumber.Value - 1) * pageSize.Value;
                query = query.Skip(skip).Take(pageSize.Value);
            }

            return query.ToList();
        }

        public T GetFirstOrDefault(
            Expression<Func<T, bool>> filter,
            string? includeProperties = null
        )
        {
            IQueryable<T> query = dbSet;

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProp in includeProperties
                         .Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            return query.FirstOrDefault(filter);
        }

        public void Remove(T entity)
        {
            dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            dbSet.RemoveRange(entities);
        }
    }

}
