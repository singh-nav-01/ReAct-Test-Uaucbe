using System;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FacilityMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;
using Petronas.Workflow.Core.Base;

namespace Petronas.Domain.Handlers.FacilityMonthlyReport
{
    public class GetFacilityMonthlyReportInfoFromTemplateHandler : BaseHandler, ICommandHandler<GetFacilityMonthlyReportInfoFromTemplateCommand, FacilityMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public GetFacilityMonthlyReportInfoFromTemplateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public FacilityMonthlyReportViewModel Execute(GetFacilityMonthlyReportInfoFromTemplateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<FacilityMonthlyReportViewModel> ExecuteAsync(GetFacilityMonthlyReportInfoFromTemplateCommand command)
        {
            var result = await GeneratePerfomanceReportHelper.GetFacilityMonthlyReportViewModelFromTemplate(unitOfWork, command);
            if (result == null) return null;

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.FacilityReport,
                new Petronas.Workflow.Core.Model.WorkflowParamBase
                {
                    RecordId = result.Id,
                    UpdatingData = new Model.Entities.FacilityMonthlyReport
                    {
                        LocationId = result.LocationId,
                        MDEnterpriseId = result.MdEnterpriseId
                    }
                });
            return result;
        }
    }
}
