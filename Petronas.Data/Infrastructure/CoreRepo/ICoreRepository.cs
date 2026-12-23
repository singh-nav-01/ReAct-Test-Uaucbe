using System;
using System.Linq;
using System.Linq.Expressions;

namespace Petronas.Data.Infrastructure
{
    public interface ICoreRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void AddOrUpdate(Expression<Func<T, object>> identifierExpression, params T[] entities);
        void Delete(T entity, bool isHardDelete = false);
        void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false);
        void Save(T entity);

        IQueryable<T> GetQuery();
        IQueryable<T> GetQuery(Expression<Func<T, bool>> where);
    }
}
