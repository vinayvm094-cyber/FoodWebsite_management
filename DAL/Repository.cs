using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace NammaVeeduRGCET.DAL
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly NammaVeeduRGCETContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(NammaVeeduRGCETContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public virtual IQueryable<T> GetAllQueryable()
        {
            return _dbSet;
        }

        public virtual T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual T GetById(object id)
        {
            return _dbSet.Find(id);
        }

        public virtual void Insert(T entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void Update(T entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(int id)
        {
            T entityToDelete = _dbSet.Find(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

        public virtual void Save()
        {
            _context.SaveChanges();
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }

        public virtual T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.FirstOrDefault(predicate);
        }

        public virtual bool Any(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Any(predicate);
        }

        public virtual int Count()
        {
            return _dbSet.Count();
        }

        public virtual int Count(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Count(predicate);
        }

        public virtual IEnumerable<T> GetPaged(int pageNumber, int pageSize)
        {
            // Convert to list first to avoid LINQ to Entities Skip() issues
            var allItems = _dbSet.ToList();
            return allItems.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public virtual IEnumerable<T> GetPaged(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate)
        {
            // Convert to list first to avoid LINQ to Entities Skip() issues
            var filteredItems = _dbSet.Where(predicate).ToList();
            return filteredItems.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        // Better paging methods with proper ordering
        public virtual IEnumerable<T> GetPagedOrdered<TKey>(int pageNumber, int pageSize, Expression<Func<T, TKey>> orderBy, bool descending = false)
        {
            var query = descending ? _dbSet.OrderByDescending(orderBy) : _dbSet.OrderBy(orderBy);
            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public virtual IEnumerable<T> GetPagedOrdered<TKey>(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate, Expression<Func<T, TKey>> orderBy, bool descending = false)
        {
            var query = _dbSet.Where(predicate);
            var orderedQuery = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
            return orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }
    }
}
