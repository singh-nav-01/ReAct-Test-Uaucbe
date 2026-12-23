using Petronas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Petronas.Data.Infrastructure
{
    public abstract class MdIntegrationRepositoryBase<T, TC> : RepositoryBase<T, TC>, IMdIntegrationRepository<T>
        where T : class, IMdEntityBase
        where TC : PetronasDbContext
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="MdRepositoryBase{T,TC}"/> class.
        /// </summary>
        /// <param name="dataContext">The data context.</param>
        protected MdIntegrationRepositoryBase(TC dataContext) : base(dataContext)
        {
        }

        #endregion


        public virtual IEnumerable<T> GetAllWithInactive()
        {
            return GetQuery(true).ToList();
        }

        public virtual IEnumerable<T> GetManyWithInactive(Expression<Func<T, bool>> where)
        {
            return GetQuery(true).Where(where).ToList();
        }

        public IQueryable<T> GetQuery(bool includeInactive = false)
        {
            var query = base.GetQuery();
            if (includeInactive)
            {
                return query;
            }

            return query.Where(m => m.IsActive);
        }

        public new IQueryable<T> GetQuery(Expression<Func<T, bool>> where)
        {
            return GetQuery().Where(where);
        }

        public IQueryable<T> GetQueryWithInactive(Expression<Func<T, bool>> where)
        {
            return GetQuery(true).Where(where);
        }
        public void AddWithoutLog(T entity)
        {
            base.Add(entity);
        }

        public void UpdateWithoutLog(T entity)
        {
            UpdateEntityObject(entity);
        }
    }
}
