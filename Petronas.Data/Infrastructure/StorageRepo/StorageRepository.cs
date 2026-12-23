using EntityFramework.DynamicFilters;
using Petronas.Core.Common;
using Petronas.Data.Helper;
using Petronas.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public class StorageRepository<T> : IRepository<T>
        where T : class, IEntityBase
    {
        #region Constructor

        public StorageRepository(DbContext dbContext)
        {
            _dbSet = dbContext.Set<T>();
            _dbContext = dbContext;
        }

        #endregion

        #region Properties

        private readonly DbSet<T> _dbSet;

        private readonly DbContext _dbContext;

        #endregion

        #region Methods

        public virtual void Add(T entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            _dbSet.Add(entity);
        }

        public virtual void AddOrUpdate(Expression<Func<T, object>> identifierExpression, params T[] entities)
        {
            _dbSet.AddOrUpdate(identifierExpression, entities);
        }

        public virtual void Update(T entity)
        {
            UpdateEntityObject(entity);
        }

        public virtual void Save(T entity)
        {
            _dbContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            _dbSet.AddOrUpdate(t => t.Id, entity);
        }

        /// <summary>
        ///     Deletes the specified context.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <param name="isHardDelete">is hard delete?</param>
        public virtual void Delete(T entity, bool isHardDelete = false)
        {
            if (isHardDelete)
            {
                _dbSet.Remove(entity);
                _dbContext.Entry(entity).State = EntityState.Detached;
            }
            else
            {
                entity.IsDeleted = true;
                UpdateEntityObject(entity);
            }
        }

        /// <summary>
        ///     Deletes the specified context.
        /// </summary>
        /// <param name="where">The where.</param>
        /// <param name="isHardDelete">is hard delete?</param>
        public virtual void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false)
        {
            var entities = GetQuery(where).AsEnumerable();
            foreach (var entity in entities) Delete(entity, isHardDelete);
        }

        /// <summary>
        ///     Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public virtual T GetById(Guid id)
        {
            return _dbSet.Find(id);
        }

        public virtual Task<T> GetByIdAsync(Guid id)
        {
            return _dbSet.FindAsync(id);
        }

        public IQueryable<T> GetQueryById(Guid id)
        {
            return GetQuery(m => m.Id == id);
        }

        // Example: unitOfWork.AssurancePlanRepository.GetPropertyByRecordId(id, m => m.Id)
        public Task<TResult> GetPropertyById<TResult>(Guid id,
            Expression<Func<T, TResult>> selector)
        {
            return GetQueryById(id).Select(selector).FirstOrDefaultAsync();
        }

        public IQueryable<T> GetQuery()
        {
            return _dbSet.AsQueryable();
        }
        public IQueryable<T> GetQueryAsNoTracking()
        {
            return _dbSet.AsNoTracking();
        }

        public IQueryable<T> GetQuery(Expression<Func<T, bool>> where)
        {
            return GetQuery().Where(where);
        }
        public IQueryable<T> GetQueryAsNoTracking(Expression<Func<T, bool>> where)
        {
            return GetQueryAsNoTracking().Where(where);
        }

        public IQueryable<T> GetQueryWithDeleted()
        {
            _dbContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            return GetQuery();
        }

        public IQueryable<T> SearchByQuery(List<string> fieldvalues, List<string> fieldNames, bool? IsActive)
        {
            if (IsActive != null && IsActive == false)
                _dbContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            var query = _dbSet.Where(s => s.Id != null);
            if (IsActive != null)
                query = query.Where(s => s.IsDeleted == !IsActive.Value);
            if (fieldvalues != null && fieldvalues.Count > 0)
                for (var index = 0; index < fieldvalues.Count; index++)
                    if (!string.IsNullOrEmpty(fieldvalues[index]) && !string.IsNullOrEmpty(fieldNames[index]))
                        query = query.FilterCustom(fieldNames[index], fieldvalues[index]);
            return query.AsQueryable();
        }

        /// <summary>
        ///     SQLs the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="jobName">Name of the job.</param>
        /// <returns></returns>
        public virtual IQueryable<T> SqlQuery(string query, string jobName)
        {
            //params object[] parameters
            var latParam = new ObjectParameter("@job_name", jobName);

            object[] parameters = { latParam };

            return _dbSet.SqlQuery(query, parameters).AsQueryable();
        }

        public T Refresh(T entity)
        {
            _dbContext.Entry(entity).State = EntityState.Detached;
            return GetById(entity.Id);
        }

        public int SaveChanges()
        {
            throw new NotImplementedException();
        }

        protected virtual void UpdateEntityObject(T entity)
        {
            _dbSet.Attach(entity);
            _dbContext.Entry(entity).State = EntityState.Modified;
            _dbContext.Entry(entity).GetDatabaseValues().ToObject();
        }

        #endregion
    }
}