using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RegulatoryNonCompliance;
using Petronas.Domain.ViewModel.RegulatoryNonCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.RegulatoryNonCompliance
{
    public class RegulatoryNonComplianceCreateUpdateHandler : BaseHandler, ICommandHandler<RegulatoryNonComplianceCreateUpdateCommand, RegulatoryNonComplianceViewModel>
    {

        private IApplicationSignInManager _signInManager;
        
        public RegulatoryNonComplianceCreateUpdateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public RegulatoryNonComplianceViewModel Execute(RegulatoryNonComplianceCreateUpdateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RegulatoryNonComplianceViewModel> ExecuteAsync(RegulatoryNonComplianceCreateUpdateCommand command)
        {
            if (command.FormMode == Constant.Performance.FormMode.Create)
            {
                //command.Id = Guid.NewGuid();
                var regulatoryNonCompliance = new Model.Entities.RegulatoryNonCompliance
                {
                    Id = command.Id,
                    FacilityMonthlyReportId = command.FacilityMonthlyReportId,
                    IsFineorCompound = command.IsFineorCompound,
                    TypeofNonCompliance = command.TypeofNonCompliance,
                    TypeofNonComplianceOtherSpecify = command.TypeofNonComplianceOtherSpecify,
                    Description = command.Description,
                    Authority = command.Authority,
                    AuthorityOtherSpecify = command.AuthorityOtherSpecify,
                };

                unitOfWork.RegulatoryNonComplianceRepository.Add(regulatoryNonCompliance);
            }
            else if (command.FormMode == Constant.Performance.FormMode.Edit) /* Update RegulatoryNonCompliance Info */
            {
                Model.Entities.RegulatoryNonCompliance entity = await unitOfWork.RegulatoryNonComplianceRepository.GetByIdAsync(command.Id);

                if (entity != null)
                {
                    entity.FacilityMonthlyReportId = command.FacilityMonthlyReportId;
                    entity.IsFineorCompound = command.IsFineorCompound;
                    entity.TypeofNonCompliance = command.TypeofNonCompliance;
                    entity.TypeofNonComplianceOtherSpecify = command.TypeofNonComplianceOtherSpecify;
                    entity.Description = command.Description;
                    entity.Authority = command.Authority;
                    entity.AuthorityOtherSpecify = command.AuthorityOtherSpecify;

                    unitOfWork.RegulatoryNonComplianceRepository.Update(entity);
                }
            }

            await unitOfWork.SaveChangesAsync();

            RegulatoryNonComplianceViewModel itemResult = new RegulatoryNonComplianceViewModel
            {
                Id = command.Id
            };

            return itemResult;
        }
    }
}
