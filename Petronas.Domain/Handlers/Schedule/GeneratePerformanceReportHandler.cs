using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FacilityMonthlyReport;
using Petronas.Domain.Commands.RCDMonthlyReport;
using Petronas.Domain.Commands.Schedule;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Workflow.Implementation.SubWorkflowFacilityMonthyReportBase;


namespace Petronas.Domain.Handlers.Schedule
{
    public class GeneratePerformanceReportHandler : BaseHandler, ICommandHandler<CreateRcdFacilityReportCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public GeneratePerformanceReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }
        public bool Execute(CreateRcdFacilityReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateRcdFacilityReportCommand request)
        {
            var reportPriodModel = new GeneralReportPeriodModel
            {
                Month = DateTime.Now.AddMonths(-1).Month,
                Year = DateTime.Now.AddMonths(-1).Year
            };

            var allLocationIsPerformanceReportRequired = await unitOfWork.MDLocationRepository.GetQuery()
                    .Where(x => x.IsPerformanceReportRequired.HasValue &&
                                x.IsPerformanceReportRequired.Value)
                    .Select(x => new MdLocationViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        AcronymName = x.Name,
                        ParentLocationId = x.LocationParentId,
                        IsPerformanceReportRequired = x.IsPerformanceReportRequired,
                        MDEnterpriseId = x.MDEnterpriseId,
                        LocationTypeName = x.LocationType.Name,

                        IsExistedRcdReport = x.LocationType.Name == Constant.LocationType.Root &&
                                             x.RCDMonthlyReports.Any(o => o.ReportingPeriodYear == reportPriodModel.Year &&
                                                                          o.ReportingPeriodMonth == reportPriodModel.Month),
                        IsExistedFacilityReport = x.FacilityMonthlyReports.Any(o => o.ReportingPeriodYear == reportPriodModel.Year &&
                                                                                     o.ReportingPeriodMonth == reportPriodModel.Month),
                    }).ToListAsync();

            var allBUIds = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(t => t.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                .Select(t => t.Id)
                .ToListAsync();

            //Get all root location except locations of BU
            var rootLocations = allLocationIsPerformanceReportRequired.
                Where(x => x.LocationTypeName == Constant.LocationType.Root 
                && !allBUIds.Contains(x.MDEnterpriseId)).ToList();

            var facilityMonthlyReportViewmodel = await GeneratePerfomanceReportHelper.GetFacilityReportDataFromTemplate(unitOfWork, true);

            var rcdReport = new ShouldUpdateRCDReportDataCommandBase(_componentContext);

            foreach (var rootLocation in rootLocations)
            {
                //Get all child location in root
                var childLocations = EnterpriseLocationHelper.GetAllChildLocation(allLocationIsPerformanceReportRequired, rootLocation.Id).ToList();

                if (!rootLocation.IsExistedRcdReport)
                {
                    if (!childLocations.Any())
                    {
                        var getRcdMonthlyReportTemplate = new GetRCDMonthlyReportInfoFromTemplateCommand
                        {
                            LocationId = rootLocation.Id
                        };

                        var data = await GeneratePerfomanceReportHelper.GetRcdMonthlyReportViewModelFromTemplate(unitOfWork, getRcdMonthlyReportTemplate);

                        var rcdMonthlyReportCreateCommand = new RCDMonthlyReportCreateCommand { Data = data };

                        // Create RCD report by facility
                        await GeneratePerfomanceReportHelper.CreateRcdMonthlyReport(unitOfWork, _componentContext, rcdMonthlyReportCreateCommand, rootLocation.MDEnterpriseId);
                    }
                    else
                    {
                        var childLocationIds = childLocations.Select(x => x.Id).ToList();

                        var facilityReport = await unitOfWork.FacilityMonthlyReportRepository.GetQuery()
                                                             .Where(o => o.ReportingPeriodYear == reportPriodModel.Year &&
                                                                         o.ReportingPeriodMonth == reportPriodModel.Month &&
                                                                         o.Status == Constant.Performance.PerformanceReportStatus.Reviewed &&
                                                                         childLocationIds.Contains(o.LocationId))
                                                             .FirstOrDefaultAsync();

                        //Is Any facility Report create Rcd Report
                        if (facilityReport != null)
                            await rcdReport.CheckAndCreateUpdateRCDReport(facilityReport);
                    }
                }

                // Create all child location IsPerformanceReportRequired not existed of previor month
                foreach (var childLocation in childLocations)
                {
                    if (childLocation.IsExistedFacilityReport)
                        continue;

                    foreach (var item in facilityMonthlyReportViewmodel.ReportSectionViewModel)
                    {
                        item.Id = Guid.NewGuid();
                    }

                    var commandData = new FacilityMonthlyReportCreateCommand
                    {
                        Data = facilityMonthlyReportViewmodel,
                    };
                    var templateCommand = new GetFacilityMonthlyReportInfoFromTemplateCommand { LocationId = childLocation.Id };

                    await GeneratePerfomanceReportHelper.SetFacilityReportReportNumberbyLocationInfo(unitOfWork, templateCommand, commandData.Data);

                    bool result = await GeneratePerfomanceReportHelper.CreateFacilityReport(unitOfWork, _componentContext, commandData, childLocation.MDEnterpriseId);
                }
            }
            return true;
        }
    }
}