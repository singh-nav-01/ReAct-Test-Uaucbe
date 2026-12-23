using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Handlers;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs
{
    public interface IResetOrganizationTreeJob
    {
        Task ResetOrgTree();
    }

    public class ResetOrganizationTreeJob : IResetOrganizationTreeJob
    {
        public async Task ResetOrgTree()
        {
            using (var dbContext = new PetronasDbContext())
            {
                using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
                {
                    var handler = new GetOrganizationTreeHandler(unitOfWork);
                    var command = new GetOrganizationTreeCommand();
                    await handler.ExecuteAsync(command);
                }
            }
        }
    }
}