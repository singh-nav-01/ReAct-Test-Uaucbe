using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDActivity;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDActivity
{
    public class GetAllActivitiesByEnterpriseIdHandler : BaseHandler, ICommandHandler<GetAllActivitiesByEnterpriseIdCommand, List<KeyValueViewModel>>
    {
        public GetAllActivitiesByEnterpriseIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetAllActivitiesByEnterpriseIdCommand request)
        {
            var result = await unitOfWork.MDActivityRepository.GetQuery()
                                        .Where(s => s.MDEnterpriseId == request.EnterpriseId)
                                        .OrderBy(c => c.Name)
                                        .Select(m => new KeyValueViewModel
                                        {
                                            IdGuid = m.Id,
                                            Name = m.Name
                                        })
                                        .ToListAsync();

            return result;
        }
    }
}
