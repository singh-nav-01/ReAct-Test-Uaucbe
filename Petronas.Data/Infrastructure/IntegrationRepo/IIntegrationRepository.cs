using Petronas.Model;
using System;

namespace Petronas.Data.Infrastructure
{
    public interface IIntegrationRepository<T> : IRepository<T> where T : IEntityBase
    {
        void AddWithoutLog(T entity);

        void UpdateWithoutLog(T entity);

        void IntegrationJobLog(string tableName, Guid id);
    }
}
