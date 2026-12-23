using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetLastUpdatedHandler : BaseHandler, ICommandHandler<GetLastUpdatedCommand, DateTime>
    {
        public GetLastUpdatedHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<DateTime> ExecuteAsync(GetLastUpdatedCommand request)
        {
            DateTime result = DateTime.MinValue;
            try
            {
                result = unitOfWork.UAUCAnalyticRepository.GetQuery()
                   .Max(d => d.InsertedAt);
            }
            catch
            {
                result = DateTime.Today;
            }

            return result;
        }
    }
}
