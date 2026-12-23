using Petronas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Petronas.Data.Infrastructure
{
    public interface IMdRepository<T> : IRepository<T> where T : IMdEntityBase
    {
        IEnumerable<T> GetAllWithInactive();
        IEnumerable<T> GetManyWithInactive(Expression<Func<T, bool>> where);
        IQueryable<T> GetQuery(bool includeInactive = false);
        new IQueryable<T> GetQuery(Expression<Func<T, bool>> where);
        IQueryable<T> GetQueryWithInactive(Expression<Func<T, bool>> where);
        IEnumerable<T> GetMany(Expression<Func<T, bool>> where);
    }
}