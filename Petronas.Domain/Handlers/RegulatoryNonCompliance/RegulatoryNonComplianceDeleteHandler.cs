using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.RegulatoryNonCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.RegulatoryNonCompliance
{
    public class RegulatoryNonComplianceDeleteHandler : BaseHandler, ICommandHandler<RegulatoryNonComplianceDeleteCommand, Guid>
    {
        public RegulatoryNonComplianceDeleteHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public Guid Execute(RegulatoryNonComplianceDeleteCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<Guid> ExecuteAsync(RegulatoryNonComplianceDeleteCommand request)
        {
            unitOfWork.RegulatoryNonComplianceRepository.Delete(t => t.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return request.Id;
        }
    }
}
