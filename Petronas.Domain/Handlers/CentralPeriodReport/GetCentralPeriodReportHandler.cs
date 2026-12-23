using System;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.CentralPeriodReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.CentralPeriodReport;

namespace Petronas.Domain.Handlers.CentralPeriodReport
{
    public class GetCentralPeriodReportHandler : BaseHandler, ICommandHandler<GetCentralPeriodReportCommand, CentralPeriodReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;


        public GetCentralPeriodReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public CentralPeriodReportViewModel Execute(GetCentralPeriodReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<CentralPeriodReportViewModel> ExecuteAsync(GetCentralPeriodReportCommand command)
        {
            var item = await unitOfWork.CentralMonthlyReportRepository.GetByIdAsync(command.Id);

            //var workflowInstance = unitOfWork.WorkflowInstanceRepository.GetById(item.WorkflowInstanceId);

            //item.Status = (workflowInstance != null)
            //    ? workflowInstance.WorkflowState.StateStatus
            //    : string.Empty;

          
            return null;
        }
    }
}
