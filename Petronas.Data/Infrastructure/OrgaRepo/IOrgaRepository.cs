using Petronas.Model.Entities;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public interface IOrgaRepository<T> where T : class, IOracleEntityBase
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity, bool isHardDelete = false);
        void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false);

        T GetById(Guid id);
        Task<T> GetByIdAsync(Guid id);
        IQueryable<T> GetQueryById(Guid id);

        IQueryable<T> GetQuery();
        IQueryable<T> GetQuery(Expression<Func<T, bool>> where);
        IQueryable<T> GetQueryWithDeleted();

        int SaveChanges();
    }
}
