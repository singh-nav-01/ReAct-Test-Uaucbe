using Autofac;
using EntityFramework.DynamicFilters;
using Petronas.Core.Common;
using Petronas.Core.Exception;
using Petronas.Data.Helper;
using Petronas.Model;
using Petronas.Model.NotMapping.HistoryTracking;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Migrations;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public delegate void EntityUpdateNotification();

    public abstract class RepositoryBase<T, TC> : IRepository<T>
        where T : class, IEntityBase
        where TC : PetronasDbContext
    {
        #region Protected Fields

        protected readonly TC DataContext;
        protected readonly DbSet<T> Dbset;

        /// <summary>
        /// The entity update notification
        /// </summary>
        protected EntityUpdateNotification EntityUpdateNotification;

        private const string RepositoryCustomImplementation = "Petronas.Domain.RepositoryImplementation.RepositoryImplementation";

        #endregion

        #region Constants

        /// <summary>
        /// The repository custom implementation
        /// </summary>

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RepositoryBase{T, TDbContext}"/> class.
        /// </summary>
        /// <param name="dataContext">The data context.</param>
        protected RepositoryBase(TC dataContext)
        {
            DataContext = dataContext;
            Dbset = dataContext.Set<T>();

            //enalbe filter globally with IsDeleted = false 
            DataContext.EnableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);

            //add log history
            dataContext.TableUpdatedEvent += TableUpdatedEvent;
            dataContext.LogHistoryTrackerEvent = LogHistoryTrackerEvent;
        }

        /// <summary>
        /// Tables the updated event.
        /// </summary>
        /// <param name="changedEntities">The changed entities.</param>
        private void TableUpdatedEvent(IEnumerable<DbEntityEntry> changedEntities)
        {
            var entityChange = changedEntities.Where(w =>
            {
                var baseType = ObjectContext.GetObjectType(w.Entity.GetType()).BaseType;
                return baseType != null && baseType.ToString() == typeof(IEntityBase).ToString();
            }).Select(s => ObjectContext.GetObjectType(s.Entity.GetType()).ToString()).Distinct();
            if (EntityUpdateNotification != null && entityChange.Any(a => a == typeof(T).ToString()))
            {
                EntityUpdateNotification();
            }
        }

        /// <summary>
        /// Logs the history tracker event.
        /// </summary>
        /// <param name="changedEntities">The changed entities.</param>
        private void LogHistoryTrackerEvent(IEnumerable<DbEntityEntry> changedEntities)
        {
            var baseImplementation = ResolveRepositoryBaseImplementation();
            if (baseImplementation == null) return;

            var entities = changedEntities.Where(w => ObjectContext.GetObjectType(w.Entity.GetType()).GetInterfaces().Contains(typeof(IHistoryTracker)));

            foreach (var entity in entities)
            {
                baseImplementation.LogHistoryTracking(entity);
            }

            var dynamicEntites = changedEntities.Where(w => ObjectContext.GetObjectType(w.Entity.GetType()).GetInterfaces().Contains(typeof(IDynamicHistoryTracker)));

            foreach (var entity in dynamicEntites)
            {
                baseImplementation.LogDynamicHistoryTracking(entity);
            }
        }

        /// <summary>
        /// Resolves the repository base implementation.
        /// </summary>
        /// <returns></returns>
        private RepositoryBaseImplementation ResolveRepositoryBaseImplementation()
        {
            if (DataContext.Container == null || !DataContext.Container.IsRegisteredWithKey<RepositoryBaseImplementation>(RepositoryCustomImplementation))
                return null;
            return DataContext.Container.ResolveNamed<RepositoryBaseImplementation>(RepositoryCustomImplementation);
        }

        #endregion

        #region Private Methods

        public void UpdateEntityObject(T entity)
        {
            Dbset.Attach(entity);
            DataContext.Entry(entity).State = EntityState.Modified;
            DataContext.Entry(entity).GetDatabaseValues().ToObject();
        }
        #endregion

        #region Virtual Methods

        public virtual void Add(T entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            Dbset.Add(entity);
        }

        public virtual void Add(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                Add(entity);
            }
        }

        public virtual void AddOrUpdate(Expression<Func<T, object>> identifierExpression, params T[] entities)
        {
            Dbset.AddOrUpdate(identifierExpression, entities);
        }

        public virtual void Update(T entity)
        {
            entity.UpdatedAt = DateTime.Now;
            var currentUserId = Guid.Empty;
            try
            {
                currentUserId = CurrentUserId;
            }
            catch
            {
                // ignored
            }

            entity.UpdatedById = currentUserId;
            UpdateEntityObject(entity);
        }

        public virtual void Save(T entity)
        {
            DataContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            Dbset.AddOrUpdate(t => t.Id, entity);
        }

        /// <summary>
        /// Deletes the specified context.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <param name="isHardDelete">is hard delete?</param>
        public virtual void Delete(T entity, bool isHardDelete = false)
        {
            if (isHardDelete)
            {
                Dbset.Remove(entity);
                DataContext.Entry(entity).State = EntityState.Detached;
            }
            else
            {
                entity.IsDeleted = true;
                UpdateEntityObject(entity);
            }
        }

        public virtual void Delete(IEnumerable<T> entities, bool isHardDelete = false)
        {
            foreach (var entity in entities)
            {
                Delete(entity, isHardDelete);
            }
        }

        /// <summary>
        /// Deletes the specified context.
        /// </summary>
        /// <param name="where">The where.</param>
        /// <param name="isHardDelete">is hard delete?</param>
        public virtual void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false)
        {
            var entities = GetQuery(where).AsEnumerable();
            foreach (var entity in entities)
            {
                Delete(entity, isHardDelete);
            }
        }

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public virtual T GetById(Guid id)
        {
            return Dbset.Find(id);
        }

        public virtual Task<T> GetByIdAsync(Guid id)
        {
            return Dbset.FindAsync(id);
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
            return Dbset.AsQueryable();
        }
        public IQueryable<T> GetQueryAsNoTracking()
        {
            return Dbset.AsNoTracking();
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
            DataContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            return GetQuery();
        }

        public IQueryable<T> SearchByQuery(List<string> fieldvalues, List<string> fieldNames, bool? IsActive)
        {
            if (IsActive != null && IsActive == false)
                DataContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            var query = Dbset.Where(s => s.Id != null);
            if (IsActive != null)
                query = query.Where(s => s.IsDeleted == !IsActive.Value);
            if (fieldvalues != null && fieldvalues.Count > 0)
            {
                for (int index = 0; index < fieldvalues.Count; index++)
                {
                    if (!string.IsNullOrEmpty(fieldvalues[index]) && !string.IsNullOrEmpty(fieldNames[index]))
                        query = query.FilterCustom(fieldNames[index], fieldvalues[index]);
                }
            }
            return query.AsQueryable();
        }

        /// <summary>
        /// SQLs the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="jobName">Name of the job.</param>
        /// <returns></returns>
        public virtual IQueryable<T> SqlQuery(string query, string jobName)
        {
            //params object[] parameters
            var latParam = new ObjectParameter("@job_name", jobName);

            object[] parameters = { latParam };

            return Dbset.SqlQuery(query, parameters).AsQueryable();
        }

        public T Refresh(T entity)
        {
            DataContext.Entry(entity).State = EntityState.Detached;
            return GetById(entity.Id);
        }

        public int SaveChanges()
        {
            try
            {
                return DataContext.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                throw new FormattedDbEntityValidationException(e);
            }
        }

        #endregion

        protected abstract Guid CurrentUserId { get; }
        protected abstract string CurrentUserName { get; }
    }
}
