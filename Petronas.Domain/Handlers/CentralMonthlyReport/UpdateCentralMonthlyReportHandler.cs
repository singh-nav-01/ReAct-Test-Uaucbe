using System;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.CentralMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.CentralMonthlyReport;
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class UpdateCentralMonthlyReportHandler : BaseHandler, ICommandHandler<Commands.CentralMonthlyReport.UpdateCentralMonthlyReportCommand, CentralMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public UpdateCentralMonthlyReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public CentralMonthlyReportViewModel Execute(UpdateCentralMonthlyReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<CentralMonthlyReportViewModel> ExecuteAsync(UpdateCentralMonthlyReportCommand request)
        {
            if (request.Data.Id != Guid.Empty)
            {
                var entity = await unitOfWork.CentralMonthlyReportRepository.GetByIdAsync(request.Data.Id);

                // Trigger workflow
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.Execute(new WorkflowExecutionParam
                {
                    RecordId = request.Data.Id,
                    CommandId = request.Data.CommandId,
                    UpdatingData = entity,
                    ReferenceNo = entity.ReportNo
                });

                await unitOfWork.SaveChangesAsync();

                request.Data.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, entity.Id, entity, WorkflowConfigurationConstant.WorkflowName.CentralReport);

                return request.Data;
            }

            return null;
        }
    }
}
