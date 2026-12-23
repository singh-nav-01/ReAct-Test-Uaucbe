using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.RootCause;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.RootCause
{
    public class GetRootCauseHandler : BaseHandler, ICommandHandler<GetRootCauseCommand, IEnumerable<RootCauseModel>>
    {
        public GetRootCauseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public IEnumerable<RootCauseModel> Execute(GetRootCauseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<RootCauseModel>> ExecuteAsync(GetRootCauseCommand request)
        {
            var query = unitOfWork.RootCauseRepository.GetQuery(true);
            if (!string.IsNullOrEmpty(request.IsActive) && !request.IsActive.Equals(Constant.STATUS_ALL))
            {
                query = query.Where(x => request.IsActive.Equals(Constant.STATUS_ACTIVE) ? x.IsActive == true : x.IsActive == false);
            }
            if (request.RootCauseId.HasValue)
            {
                query = query.Where(t => t.Id == request.RootCauseId.Value);
            }
            else
            {
                query = query.Where(t => t.Name == request.Name);
            }

            var result = await query.OrderBy(t => t.Name).Select(t => new RootCauseModel
            {
                Id = t.Id,
                Description = t.Description,
                Name = t.Name,
                IsActive = t.IsActive
            }).ToListAsync();

            return result;
        }
    }
}
