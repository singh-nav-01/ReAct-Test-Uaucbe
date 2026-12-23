using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RCDMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Workflow.Core.Base;
using System;
using System.Threading.Tasks;
using Petronas.Domain.ViewModel.RCDMonthlyReport;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class GetRCDMonthlyReportInfoFromTemplateHandler : BaseHandler, ICommandHandler<GetRCDMonthlyReportInfoFromTemplateCommand, RCDMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public GetRCDMonthlyReportInfoFromTemplateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public RCDMonthlyReportViewModel Execute(GetRCDMonthlyReportInfoFromTemplateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RCDMonthlyReportViewModel> ExecuteAsync(GetRCDMonthlyReportInfoFromTemplateCommand command)
        {
            var result = await GeneratePerfomanceReportHelper.GetRcdMonthlyReportViewModelFromTemplate(unitOfWork, command);

            if (result == null)
                return null;

            var wfBase = new WorkflowConfigurationBase(_componentContext);

            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility,
                new Petronas.Workflow.Core.Model.WorkflowParamBase
                {
                    RecordId = result.Id,
                    UpdatingData = new Model.Entities.RCDMonthlyReport
                    {
                        LocationId = result.LocationId,
                        MDEnterpriseId = result.MDEnterpriseId
                    }
                });

            return result;
        }
    }
}
