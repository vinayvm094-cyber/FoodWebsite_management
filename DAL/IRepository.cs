using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace NammaVeeduRGCET.DAL
{
    public interface IRepository<T> where T : class
    {
        // Basic CRUD operations
        IEnumerable<T> GetAll();
        IQueryable<T> GetAllQueryable();
        T GetById(int id);
        T GetById(object id);
        void Insert(T entity);
        void Update(T entity);
        void Delete(int id);
        void Delete(T entity);
        void Save();

        // Advanced operations
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        T FirstOrDefault(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate);
        int Count();
        int Count(Expression<Func<T, bool>> predicate);

        // Paging
        IEnumerable<T> GetPaged(int pageNumber, int pageSize);
        IEnumerable<T> GetPaged(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate);

        // Better paging with ordering
        IEnumerable<T> GetPagedOrdered<TKey>(int pageNumber, int pageSize, Expression<Func<T, TKey>> orderBy, bool descending = false);
        IEnumerable<T> GetPagedOrdered<TKey>(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate, Expression<Func<T, TKey>> orderBy, bool descending = false);
    }
}
