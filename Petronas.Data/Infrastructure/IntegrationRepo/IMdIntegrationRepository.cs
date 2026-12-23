using Petronas.Model;
using System.Linq;

namespace Petronas.Data.Infrastructure
{
    public interface IMdIntegrationRepository<T> : IRepository<T> where T : IMdEntityBase
    {

        IQueryable<T> GetQuery(bool includeInactive = false);


        void AddWithoutLog(T entity);

        void UpdateWithoutLog(T entity);
    }
}

