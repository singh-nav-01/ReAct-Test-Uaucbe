using System.Data.Entity.Infrastructure;

namespace Petronas.Model.NotMapping.HistoryTracking
{
    public abstract class RepositoryBaseImplementation
    {
        public virtual void LogHistoryTracking(DbEntityEntry dbEntityEntry) { }

        public virtual void LogDynamicHistoryTracking(DbEntityEntry dbEntityEntry) { }
    }
}
