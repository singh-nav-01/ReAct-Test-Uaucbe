using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class EndorseUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportEndorseCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;
        public EndorseUaucReportHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(UAUCReportEndorseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportEndorseCommand request)
        {
            var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.RecordId);
            entity.IsProcessSafety = request.IsProcessSafety;

            if (entity.EndorserUserId.HasValue)
            {
                entity.EndorsedDate = DateTime.Now;
            }
            if (entity.ResumptionAuthorityId.HasValue)
            {
                entity.ResumptionAuthorityDate = DateTime.Now;
            }
            entity.EndorserResumptionDepartmentId = request.EndorserResumptionDepartmentId ?? entity.EndorserResumptionDepartmentId;
            UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.EndorserUserId ?? entity.ResumptionAuthorityId, entity.EndorserResumptionDepartmentId, entity.MDEnterpriseId);
            
            if (entity.IsNearMiss)
            {
                entity.IsHighPotential = request.IsHighPotential;
                entity.InvestigationRootCause = request.InvestigationRootCause;

                var investigationDetails = unitOfWork.UAUCInvestigationRepository.GetQuery()
                        .Where(x => x.UAUCReportId == entity.Id)
                        .ToList();

                if (investigationDetails.Any() && request.InvestigationDetail != null)
                {
                    foreach (var item in investigationDetails)
                    {
                        var investigation = request.InvestigationDetail.FirstOrDefault(x => x.Id == item.Id);

                        if (investigation != null)
                        {
                            item.Question = investigation.Question;
                            item.Answer = investigation.Answer;
                            item.Order = investigation.Order;

                            unitOfWork.UAUCInvestigationRepository.Update(item);
                        }
                    }

                }
            }

            if (request.TypeOfEmergencyResponseId.HasValue && request.TypeOfEmergencyResponseId != Guid.Empty)
            {
                entity.TypeOfEmergencyResponseId = request.TypeOfEmergencyResponseId;
            }

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.UAUCReportRepository.Update(entity);

            await unitOfWork.SaveChangesAsync();

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Title = entity.Observation,
                ReferenceNo = entity.ReportNo,
                OnPostCommandExecution = (recordId, command, state) =>
                {
                    entity.Status = state.DisplayName;
                    return "";
                }
            });

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
