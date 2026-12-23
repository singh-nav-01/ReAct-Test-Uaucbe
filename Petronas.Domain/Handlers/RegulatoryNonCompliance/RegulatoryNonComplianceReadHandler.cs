using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.RegulatoryNonCompliance;
using Petronas.Domain.ViewModel.RegulatoryNonCompliance;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.RegulatoryNonCompliance
{
    public class RegulatoryNonComplianceReadHandler : BaseHandler, ICommandHandler<RegulatoryNonComplianceReadCommand, RegulatoryNonComplianceViewModel>
    {
        public RegulatoryNonComplianceReadHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public RegulatoryNonComplianceViewModel Execute(RegulatoryNonComplianceReadCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RegulatoryNonComplianceViewModel> ExecuteAsync(RegulatoryNonComplianceReadCommand command)
        {
            var result = await unitOfWork.RegulatoryNonComplianceRepository.GetQuery()
                .Where(t => t.Id == command.Id)
                .Select(item => new RegulatoryNonComplianceViewModel
                {
                    Id = item.Id,
                    FacilityMonthlyReportId = item.FacilityMonthlyReportId,
                    IsFineorCompound = item.IsFineorCompound,
                    TypeofNonCompliance = item.TypeofNonCompliance,
                    TypeofNonComplianceOtherSpecify = item.TypeofNonComplianceOtherSpecify,
                    Description = item.Description,
                    Authority = item.Authority,
                    AuthorityOtherSpecify = item.AuthorityOtherSpecify
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
