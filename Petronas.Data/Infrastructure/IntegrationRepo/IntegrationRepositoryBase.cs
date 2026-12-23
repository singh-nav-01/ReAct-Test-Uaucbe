using Petronas.Model;
using System;

namespace Petronas.Data.Infrastructure
{
    public abstract class IntegrationRepositoryBase<T, TC> : RepositoryBase<T, TC>, IIntegrationRepository<T>
        where T : class, IEntityBase
        where TC : PetronasDbContext
    {

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RepositoryBase{T,TC}"/> class.
        /// </summary>
        /// <param name="dataContext">The data context.</param>
        protected IntegrationRepositoryBase(TC dataContext) : base(dataContext)
        {
        }

        #endregion

        public void AddWithoutLog(T entity)
        {
            base.Add(entity);
        }
        public void UpdateWithoutLog(T entity)
        {
            UpdateEntityObject(entity);
        }

        public virtual void IntegrationJobLog(string tableName, Guid id)
        {
        }
    }
}
