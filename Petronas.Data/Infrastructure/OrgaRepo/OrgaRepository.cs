using EntityFramework.DynamicFilters;
using Petronas.Core.Common;
using Petronas.Core.Exception;
using Petronas.Model.Entities;
using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public class OrgaRepository<T> : IOrgaRepository<T>
        where T : class, IOracleEntityBase
    {
        protected readonly PetronasDbContext DataContext;
        protected readonly DbSet<T> Dbset;

        public OrgaRepository(PetronasDbContext dataContext)
        {
            DataContext = dataContext;
            Dbset = dataContext.Set<T>();

            //enalbe filter globally with IsDeleted = false
            DataContext.EnableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
        }

        public void Add(T entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            Dbset.Add(entity);
        }

        public void Delete(T entity, bool isHardDelete = false)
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

        public void Delete(Expression<Func<T, bool>> where, bool isHardDelete = false)
        {
            var entities = GetQuery(where).AsEnumerable();
            foreach (var entity in entities)
            {
                Delete(entity, isHardDelete);
            }
        }

        public T GetById(Guid id)
        {
            return Dbset.Find(id);
        }

        public Task<T> GetByIdAsync(Guid id)
        {
            return Dbset.FindAsync(id);
        }

        public IQueryable<T> GetQuery()
        {
            return Dbset.AsQueryable();
        }

        public IQueryable<T> GetQuery(Expression<Func<T, bool>> where)
        {
            return GetQuery().Where(where);
        }

        public IQueryable<T> GetQueryById(Guid id)
        {
            return GetQuery(m => m.Id == id);
        }

        public IQueryable<T> GetQueryWithDeleted()
        {
            DataContext.DisableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
            return GetQuery();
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

        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.Now;
            UpdateEntityObject(entity);
        }

        private void UpdateEntityObject(T entity)
        {
            Dbset.Attach(entity);
            DataContext.Entry(entity).State = EntityState.Modified;
        }
    }
}
