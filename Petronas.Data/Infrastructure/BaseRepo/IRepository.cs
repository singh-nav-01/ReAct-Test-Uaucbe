using Petronas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public interface IRepository<T> where T : IEntityBase
    {
        void Add(T entity);
        void Update(T entity);
        void AddOrUpdate(Expression<Func<T, object>> identifierExpression, params T[] entities);
        void Delete(T entity, bool isHardDelete = false);
        void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false);
        void Save(T entity);

        T GetById(Guid id);
        Task<T> GetByIdAsync(Guid id);
        IQueryable<T> GetQueryById(Guid id);
        Task<TResult> GetPropertyById<TResult>(Guid id, Expression<Func<T, TResult>> selector);

        IQueryable<T> GetQuery();
        IQueryable<T> GetQuery(Expression<Func<T, bool>> where);
        IQueryable<T> GetQueryWithDeleted();

        IQueryable<T> SearchByQuery(List<string> fieldvalues, List<string> fieldNames, bool? IsActive);
        IQueryable<T> SqlQuery(string query, string jobName);
        T Refresh(T entity);
        int SaveChanges();
        IQueryable<T> GetQueryAsNoTracking();
        IQueryable<T> GetQueryAsNoTracking(Expression<Func<T, bool>> where);
    }
}
