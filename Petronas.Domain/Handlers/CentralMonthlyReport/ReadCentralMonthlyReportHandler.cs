using System;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.CentralMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.CentralMonthlyReport;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class ReadCentralMonthlyReportHandler : BaseHandler, ICommandHandler<ReadCentralMonthlyReportCommand, CentralMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;


        public ReadCentralMonthlyReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public CentralMonthlyReportViewModel Execute(ReadCentralMonthlyReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<CentralMonthlyReportViewModel> ExecuteAsync(ReadCentralMonthlyReportCommand command)
        {
            var item = await unitOfWork.CentralMonthlyReportRepository.GetByIdAsync(command.Id);

            //var workflowInstance = unitOfWork.WorkflowInstanceRepository.GetById(item.WorkflowInstanceId);

            //item.Status = (workflowInstance != null)
            //    ? workflowInstance.WorkflowState.StateStatus
            //    : string.Empty;

            var result = new CentralMonthlyReportViewModel
            {
                Id = item.Id,
                Status = item.Status,
                ReportNo = item.ReportNo,
                LocationId = item.MdLocationId,
                LocationName = item.MdLocation.Name,
                MdEnterpriseId = item.MDEnterpriseId,
                InsertedBy = item.InsertedBy.DisplayName,
                ReportingPeriodYear = item.ReportingPeriodYear,
                ReportingPeriodMonth = item.ReportingPeriodMonth,

                CentralMonthlyReportSectionListViewModel = item.CentralMonthlyReportSection.Select(section => new CentralMonthlyReportSectionViewModel
                {
                    Id = section.Id,
                    CentralMonthlyReportId = section.CentralMonthlyReportId,
                    Name = section.Name,
                    SequenceNo = section.SequenceNo,
                    CentralMonthlyReportSubSectionListViewModel = section.CentralMonthlyReportSubSection.Select(subSection => new CentralMonthlyReportSubSectionViewModel
                    {
                        Id = subSection.Id
                    }).OrderBy(subSection => subSection.SequenceNo).ToList()
                }).OrderBy(section => section.SequenceNo).ToList(),

                InsertedAt = item.InsertedAt,
                UpdatedAt = item.UpdatedAt,
                UpdatedBy = item.UpdatedBy.DisplayName,
                WorkflowInstanceId = item.WorkflowInstanceId,
            };

            result.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, item.Id, item, WorkflowConfigurationConstant.WorkflowName.CentralReport);
            return result;
        }
    }
}
