using Petronas.Model;

namespace Petronas.Data.Infrastructure
{
    public interface IMdStorageRepository<T> : IRepository<T> where T : IMdEntityBase
    {

    }
}