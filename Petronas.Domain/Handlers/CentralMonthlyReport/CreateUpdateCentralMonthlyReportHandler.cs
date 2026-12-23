using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.CentralMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.CentralMonthlyReport;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Domain.ViewModel.RCDMonthlyReport;
using Petronas.Model.Entities;
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;
using Petronas.Workflow.Implementation.Models;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class CreateUpdateCentralMonthlyReportHandler : BaseHandler, ICommandHandler<CreateUpdateCentralMonthlyReportCommand, CentralMonthlyReportViewModel>
    {
        private readonly IComponentContext _componentContext;
        public CreateUpdateCentralMonthlyReportHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }

        public CentralMonthlyReportViewModel Execute(CreateUpdateCentralMonthlyReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<CentralMonthlyReportViewModel> ExecuteAsync(CreateUpdateCentralMonthlyReportCommand command)
        {
            var locationRoot = await EnterpriseLocationHelper.GetLocationRootOfHigherLevelEnterprise(unitOfWork, command.Data.MDEnterpriseId, Constant.EnterpriseType.BusinessUnit);

            // Get all RCD Monthly Report
            //Get all root location 
            var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new TreeNodeViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId
                }).ToListAsync();

            var enterpriseIds = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, locationRoot.MDEnterpriseId).ToList();

            var rcdMonthlyReports = unitOfWork.RCDMonthlyReportRepository.GetQuery()
                                             .Where(t => enterpriseIds.Contains(t.MDEnterpriseId)
                                             && t.Status == Constant.Performance.PerformanceReportStatus.Approved
                                             && t.ReportingPeriodMonth == command.Data.ReportingPeriodMonth
                                             && t.ReportingPeriodYear == command.Data.ReportingPeriodYear).OrderByDescending(t => t.InsertedAt);

            var rcdMonthlyReport = await rcdMonthlyReports.Select(x => new RCDMonthlyReportViewModel
            {
                Id = x.Id,
                LocationId = x.LocationId,
                LocationName = x.Location.Name,
                ReportingPeriodMonth = x.ReportingPeriodMonth,
                ReportingPeriodYear = x.ReportingPeriodYear,
                MDEnterpriseId = x.MDEnterpriseId,
                ReportSectionViewModels = x.RCDMonthlyReportSection.Select(z => new RCDMonthlyReportSectionViewModel
                {
                    Description = z.Description,
                    Name = z.Name,
                    SequenceNo = z.SequenceNo,
                    RCDMonthlyReportSectionTemplateId = z.RCDMonthlyReportSectionTemplateId,
                    ReportSubSectionViewModels = z.RCDMonthlyReportSubSection.Select(o => new RCDMonthlyReportSubSectionViewModel
                    {
                        Description = o.Description,
                        IsManHours = o.IsManHours.HasValue && o.IsManHours.Value,
                        Name = o.Name,
                        SequenceNo = o.SequenceNo,
                        RCDMonthlyReportSubSectionTemplateId = o.RCDMonthlyReportSubSectionTemplateId,
                        ReportDataViewModels = o.RCDMonthlyReportData.Select(data => new RCDMonthlyReportDataViewModel
                        {
                            DataType = data.DataType,
                            InternalName = data.InternalName,
                            SequenceNo = data.SequenceNo,
                            Id = data.Id,
                            DisplayName = data.DisplayName,
                            HasAvailableTooltip = data.HasAvailableTooltip,
                            HasDisplaySameRow = data.HasDisplaySameRow,
                            Tooltip = data.Tooltip,
                            OtherTooltip = data.OtherTooltip,
                        })
                    })
                })
            }).FirstOrDefaultAsync(x=> x.Id == command.Data.Id);


            var centralMonthlyReportResponsitory = unitOfWork.CentralMonthlyReportRepository.GetQuery();

            
            //Get all approved report
            var approvedCentralReport = from central in centralMonthlyReportResponsitory
                                                                  .Where(x => x.MdLocationId == locationRoot.Id &&
                                                                              x.ReportingPeriodMonth == command.Data.ReportingPeriodMonth &&
                                                                              x.ReportingPeriodYear == command.Data.ReportingPeriodYear).Take(1)

                                        join wf in unitOfWork.WorkflowInstanceRepository.GetQuery() on central.WorkflowInstanceId equals wf.Id
                                        where wf.WorkflowState.DisplayName == Constant.Performance.PerformanceReportStatus.Approved
                                        select central;

            if (rcdMonthlyReports.Any() || !approvedCentralReport.Any())
            {
                var rcdMonthlyReportApprove = rcdMonthlyReports.Where(x => x.Status == Constant.Performance.PerformanceReportStatus.Approved);

                var noOfRcdReportApproved = rcdMonthlyReportApprove.Count();

                if (noOfRcdReportApproved > 0)
                {
                    // Get all data in RCDReport list
                    var listData = new List<RCDMonthlyReportData>();
                    var listApprovedData = rcdMonthlyReportApprove.SelectMany(d => d.RCDMonthlyReportSection)
                                                                  .SelectMany(d => d.RCDMonthlyReportSubSection)
                                                                  .SelectMany(d => d.RCDMonthlyReportData);

                    if (listApprovedData.Any())
                        listData.AddRange(listApprovedData);

                    // Override TenantId for Central report
                    #region Calculate 'CentralMonthlyReport'

                    var centralReport = await centralMonthlyReportResponsitory.FirstOrDefaultAsync(x =>
                                                 x.MdLocationId == locationRoot.Id &&
                                                 x.ReportingPeriodMonth == rcdMonthlyReport.ReportingPeriodMonth &&
                                                 x.ReportingPeriodYear == rcdMonthlyReport.ReportingPeriodYear);

                    // Add if central report does not exist
                    if (centralReport == null)
                    {
                        //if (centralReport == null || command.IsReCreateReport)
                        //{
                        //    if (command.IsReCreateReport)
                        //{
                        //    if (centralReport != null)
                        //    {
                        //        unitOfWork.CentralMonthlyReportRepository.Delete(centralReport);
                        //        await unitOfWork.SaveChangesAsync();
                        //    }
                        //}

                        var newReport = await AddNewCentralMonthlyReport(unitOfWork, _componentContext, rcdMonthlyReport, locationRoot, listData, noOfRcdReportApproved);

                        await UpdateCentralMonthlyReport(unitOfWork, newReport, command.Data.ReportingPeriodYear, command.Data.ReportingPeriodMonth, listData, noOfRcdReportApproved);
                    }
                    else   // Update if central report exists
                    {
                        await UpdateCentralMonthlyReport(unitOfWork, centralReport, command.Data.ReportingPeriodYear, command.Data.ReportingPeriodMonth, listData, noOfRcdReportApproved);
                    }

                    #endregion
                    return null;
                }

                return null;
            }
            return null;
        }

        // Update 'CentralMonthlyReport'
        private async Task UpdateCentralMonthlyReport(IPetronasUnitOfWork unitOfWork, Model.Entities.CentralMonthlyReport centralReport, int year, int month, List<RCDMonthlyReportData> listData, int noOfRcdReportApproved)
        {
            var centralReportDatas = await unitOfWork.CentralMonthlyReportDataRepository.GetQuery()
                .Where(x => x.CentralMonthlyReportId == centralReport.Id).ToListAsync();

            var listDataOnshore = listData.GroupBy(d => d.InternalName).ToDictionary(d => d.Key, d => d.Sum(e => (e.OnshoreValue ?? 0) + (e.OnshoreSystemValue ?? 0)));
            var listDataOffshore = listData.GroupBy(d => d.InternalName).ToDictionary(d => d.Key, d => d.Sum(e => (e.OffshoreValue ?? 0) + (e.OffshoreSystemValue ?? 0)));

            foreach (var item in centralReportDatas)
            {
                item.OnshoreValue = listDataOnshore.ContainsKey(item.FieldName) ? listDataOnshore[item.FieldName] : 0;
                item.OffshoreValue = listDataOffshore.ContainsKey(item.FieldName) ? listDataOffshore[item.FieldName] : 0;
            }

            RecalculateData(unitOfWork, ref centralReportDatas, centralReport.ReportingPeriodYear, centralReport.ReportingPeriodMonth, noOfRcdReportApproved);

            await unitOfWork.SaveChangesAsync();

            //var isAnyRevertedRCDExist = (from rcd in unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(t => t.ReportingPeriodMonth == month && t.ReportingPeriodYear == year).ToList()
            //                             join wfInstance in unitOfWork.WorkflowInstanceRepository.GetQuery() on rcd.WorkflowInstanceId equals wfInstance.Id
            //                             where wfInstance.WorkflowState.StateStatus == Constants.Performance.PerformanceReportStatus.Reverted
            //                             select rcd).Any();

            //var centralReportStatus = _commonUnitOfWork.WorkflowInstanceRepository.GetById(centralReport.WorkflowInstanceId).WorkflowState.StateStatus;

            //if (centralReportStatus == Constants.Performance.PerformanceReportStatus.Reverted && !isAnyRevertedRCDExist)
            //{
            //    var pendingForVerification = GetWfState(context, Constants.Performance.PerformanceWorkflowName.CentralReport, Constants.Performance.PerformanceReportStatus.PendingForCentralVerification);

            //    StateInvoke(context, centralReport.WorkflowInstanceId, pendingForVerification);
            //}
        }

        // Add new CentralMonthlyReport
        private async Task<Model.Entities.CentralMonthlyReport> AddNewCentralMonthlyReport(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, RCDMonthlyReportViewModel rcdMonthlyReport,
                                                      MdLocationViewModel locationRoot, List<RCDMonthlyReportData> listData, int noOfRcdReportApproved)
        {
            var centralMonthlyReport = new Model.Entities.CentralMonthlyReport
            {
                Id = Guid.NewGuid(),
                ReportingPeriodMonth = rcdMonthlyReport.ReportingPeriodMonth,
                ReportingPeriodYear = rcdMonthlyReport.ReportingPeriodYear,
                ReportNo = string.Format(Constant.Performance.ReportNoFormat.MonthlyReport,
                                        locationRoot.Name,
                                        rcdMonthlyReport.ReportingPeriodYear,
                                        rcdMonthlyReport.ReportingPeriodMonth.ToString("00")),
                Status = Constant.Performance.PerformanceReportStatus.PendingForCentralVerification,
                MDEnterpriseId = locationRoot.MDEnterpriseId,
                MdLocationId = locationRoot.Id,
                CentralMonthlyReportSection = new List<CentralMonthlyReportSection>()
            };

            unitOfWork.CentralMonthlyReportRepository.Add(centralMonthlyReport);


            #region Add New 'CentralMonthlyReportMember'

            //TODO: waiting for a HA
            //var centralMonthlyReportMemberItem = new CentralMonthlyReportMember
            //{
            //    CentralMonthlyReportId = centralMonthlyReport.Id,
            //    CentralReportMemberId = rcdMonthlyReport.CentralReportMemberId,
            //};
            //unitOfWork.CentralMonthlyReportMemberRepository.Add(centralMonthlyReportMemberItem);
            //await unitOfWork.SaveChangesAsync();

            #endregion

            List<FacilityMonthlyReportDataTemplate> lstDataTemplates = await unitOfWork.FacilityMonthlyReportDataTemplateRepository.GetQuery().ToListAsync();

            // Add new CentralMonthlyReportSection
            await AddCentralMonthlyReportSection(lstDataTemplates, rcdMonthlyReport.ReportSectionViewModels, centralMonthlyReport, listData);

            var centralData = await unitOfWork.CentralMonthlyReportDataRepository.GetQueryWithDeleted()
                                        .Where(d => d.CentralMonthlyReportId == centralMonthlyReport.Id).ToListAsync();

            foreach (var data in centralData)
            {
                data.IsDeleted = listData.Where(d => d.InternalName == data.FieldName)
                                         .Select(d => d.IsDeleted)
                                         .FirstOrDefault();

                unitOfWork.CentralMonthlyReportDataRepository.Update(data);

            }
            await unitOfWork.SaveChangesAsync();

            var centralReportDatas = await unitOfWork.CentralMonthlyReportDataRepository.GetQueryWithDeleted()
                                               .Where(x => x.CentralMonthlyReportId == centralMonthlyReport.Id)
                                               .ToListAsync();

            RecalculateData(unitOfWork, ref centralReportDatas, centralMonthlyReport.ReportingPeriodYear, centralMonthlyReport.ReportingPeriodMonth, noOfRcdReportApproved);

            // Generate workflow CentralMonthlyReport
            var wfBase = new WorkflowConfigurationBase(componentContext);
            await wfBase.GenerateWorkflowInstanceForNewRecordManually(WorkflowConfigurationConstant.WorkflowName.CentralReport, centralMonthlyReport.Id, new WorkflowExecutionParam
            {
                RecordId = centralMonthlyReport.Id,
                UpdatingData = centralMonthlyReport,
                ReferenceNo = centralMonthlyReport.ReportNo
            });
            await unitOfWork.SaveChangesAsync();

            return centralMonthlyReport;
        }

        #region Add New 'CentralMonthlyReportSection'
        // Add Central Monthly Report Section
        private async Task AddCentralMonthlyReportSection(List<FacilityMonthlyReportDataTemplate> lstDataTemplates, IEnumerable<RCDMonthlyReportSectionViewModel> rcdReportSection, Model.Entities.CentralMonthlyReport centralMonthlyReport, List<RCDMonthlyReportData> listData)
        {
            rcdReportSection = rcdReportSection.ToList();
            if (!rcdReportSection.Any())
                return;

            foreach (var item in rcdReportSection)
            {
                var centralMonthlyReportSection = new CentralMonthlyReportSection
                {
                    Id = Guid.NewGuid(),
                    CentralMonthlyReportId = centralMonthlyReport.Id,
                    CentralMonthlyReport = centralMonthlyReport,
                    Description = item.Description,
                    Name = item.Name,
                    SequenceNo = item.SequenceNo,
                    CentralMonthlyReportSectionTemplateId = item.RCDMonthlyReportSectionTemplateId,
                    CentralMonthlyReportSubSection = new List<CentralMonthlyReportSubSection>()
                };

                if (centralMonthlyReportSection.Id != Guid.Empty)
                    AddCentralMonthlyReportSubSection(lstDataTemplates, item.ReportSubSectionViewModels, centralMonthlyReportSection, listData);

                centralMonthlyReport.CentralMonthlyReportSection.Add(centralMonthlyReportSection);
            }
        }

        #endregion

        #region Add New 'CentralMonthlyReportSubSection'

        // Add Central Monthly Report Sub Section
        private void AddCentralMonthlyReportSubSection(List<FacilityMonthlyReportDataTemplate> lstDataTemplates, IEnumerable<RCDMonthlyReportSubSectionViewModel> rcdReportSubSection, CentralMonthlyReportSection centralMonthlySection, List<RCDMonthlyReportData> listData)
        {
            rcdReportSubSection = rcdReportSubSection.ToList();
            // Add new Central SubSection
            if (!rcdReportSubSection.Any())
                return;

            foreach (var item in rcdReportSubSection)
            {
                var newCentralSubSection = new CentralMonthlyReportSubSection
                {
                    Id = Guid.NewGuid(),
                    CentralMonthlyReportSectionId = centralMonthlySection.Id,
                    CentralMonthlyReportSection = centralMonthlySection,
                    Description = item.Description,
                    IsManHours = item.IsManHours != null && (bool)item.IsManHours,
                    Name = item.Name,
                    SequenceNo = item.SequenceNo,
                    CentralMonthlyReportSubSectionTemplateId = item.RCDMonthlyReportSubSectionTemplateId,
                    CentralMonthlyReportData = new List<CentralMonthlyReportData>()
                };

                AddCentralMonthlyReportData(lstDataTemplates, item.ReportDataViewModels, newCentralSubSection, listData);

                centralMonthlySection.CentralMonthlyReportSubSection.Add(newCentralSubSection);
            }
        }

        #endregion


        #region Add New 'CentralMonthlyReportData'

        // Add Central Monthly Report Data
        private void AddCentralMonthlyReportData(List<FacilityMonthlyReportDataTemplate> lstDataTemplates, IEnumerable<RCDMonthlyReportDataViewModel> rcdListData, CentralMonthlyReportSubSection centralSubSection, List<RCDMonthlyReportData> listData)
        {
            rcdListData = rcdListData.ToList();
            var rcdListDataName = rcdListData.Select(t => t.InternalName).ToList();
            foreach (var item in rcdListData)
            {
                var centralItem = new CentralMonthlyReportData
                {
                    Id = Guid.NewGuid(),
                    CentralMonthlyReportSubSectionId = centralSubSection.Id,
                    DataType = item.DataType,
                    FieldName = item.InternalName,
                    SequenceNo = item.SequenceNo,
                    OnshoreValue = listData.Where(c => c.InternalName.Equals(item.InternalName))
                                           .Sum(o => (o.OnshoreValue ?? 0) + (o.OnshoreSystemValue ?? 0)),
                    OffshoreValue = listData.Where(c => c.InternalName.Equals(item.InternalName)).Sum(o =>
                                                  (o.OffshoreValue ?? 0) + (o.OffshoreSystemValue ?? 0)),
                    CentralMonthlyReportDataTemplateId = item.Id,
                    DisplayName = item.DisplayName,
                    CentralMonthlyReportId = centralSubSection.CentralMonthlyReportSection.CentralMonthlyReportId,
                    HasAvailableTooltip = item.HasAvailableTooltip,
                    HasDisplaySameRow = item.HasDisplaySameRow,
                    Tooltip = item.Tooltip,
                    OtherTooltip = item.OtherTooltip
                };
                centralSubSection.CentralMonthlyReportData.Add(centralItem);
            }

            var lstData = lstDataTemplates.Where(t => t.FacilityMonthlyReportSubSectionTemplate.Name == centralSubSection.Name &&
                                                         !rcdListDataName.Contains(t.InternalName)).ToList();
            foreach (var item in lstData)
            {
                var centralItem = new CentralMonthlyReportData
                {
                    Id = Guid.NewGuid(),
                    CentralMonthlyReportSubSectionId = centralSubSection.Id,
                    DataType = item.DataType,
                    FieldName = item.InternalName,
                    SequenceNo = item.SequenceNo,
                    OnshoreValue = listData.Where(c => c.InternalName.Equals(item.InternalName))
                                           .Sum(o => (o.OnshoreValue ?? 0) + (o.OnshoreSystemValue ?? 0)),
                    OffshoreValue = listData.Where(c => c.InternalName.Equals(item.InternalName))
                                            .Sum(o => (o.OffshoreValue ?? 0) + (o.OffshoreSystemValue ?? 0)),
                    CentralMonthlyReportDataTemplateId = item.Id,
                    DisplayName = item.DisplayName,
                    CentralMonthlyReportId = centralSubSection.CentralMonthlyReportSection.CentralMonthlyReportId,
                    HasAvailableTooltip = item.HasAvailableTooltip,
                    HasDisplaySameRow = item.HasDisplaySameRow,
                    Tooltip = item.Tooltip,
                    OtherTooltip = item.OtherTooltip
                };
                centralSubSection.CentralMonthlyReportData.Add(centralItem);
            }
        }

        #endregion

        /// <summary>
        /// Recalculate Data
        /// </summary>
        /// <param name="listData"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="noOfRcdReportApproved"></param>
        private void RecalculateData(IPetronasUnitOfWork unitOfWork, ref List<CentralMonthlyReportData> listData, int year, int month, int noOfRcdReportApproved)
        {
            var result = new CentralMonthlyReportData();
            foreach (var item in listData)
            {
                bool needUpdate = false;
                switch (item.FieldName)
                {
                    // TODO: 
                    // Check again some PI has RecalculatePercentageUnit but data type is Int
                    // Ex: OpenActionItemsfromProcessHazardAnalysis, GapClosureofMCFElement, SCECorrectiveMaintenanceOverdueOverdue  ....
                    // It makes the display value in BU report is wrong
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageAndTotalVolume.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofGrievanceCasesClosed.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofInspectionCompletedPlannedasperPRBI.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofWellControlCertificationCompliance.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.HSEMandatoryTraining.InternalName:
                    //case Constant.Performance.Migration_SeedData.PerformanceIndicators.DrugTesting.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.IndustrialHygieneExposureMonitoringCompleted.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.OverExposuretoHealthHazardsfromIndustrialHygieneExposureMonitoring.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PressureRelieveDevicesFailedonDemand.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.OpenActionItemsfromProcessHazardAnalysis.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.GapClosureofMCFElement.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.SafetyCriticalProtectiveDeviceBypass.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofInstrumentedProtectiveFunctionActivationonDemand.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.SCECorrectiveMaintenanceOverdueOverdue.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.SCEPreventiveMaintenanceOverdueOverdue.InternalName:
                    //case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofTrainingOverdueforHSECriticalPosition.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.UnstaffedHSECriticalPosition.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofTrainingOverdueforHSECriticalPosition.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsHealthiness.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.OperatingProcedureReviewedvsScheduled.InternalName:
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillance.InternalName:
                        result = RecalculatePercentageUnit(item, noOfRcdReportApproved);
                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName:
                        result = GetDataFataAccidentRate(unitOfWork, listData, year, month);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseFrequencyTRCF.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseTRC.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryFrequencyLTIF.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryLTI.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofSCPM.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofSafetyCriticalPreventiveMaintenanceSCPMOverdue.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalSCPMworkorder.InternalName, 100, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofSCCMOverdue.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofSafetyCriticalCorrectiveMaintenanceSCCMOverdue.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalSCCMworkorder.InternalName, 100, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalVehicleAccidentRate.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofFatalVehiclesAccidents.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.SeriousVehicleAccidentRateSVAR.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofSeriousVehicleAccidents.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalVehicleAccidentRate.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofVehicleAccidents.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessFrequency.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessTROI.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, 1e6, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceplanned.InternalName:
                        var first = listData.FirstOrDefault(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofaccumulativetestingcompleted.InternalName);
                        var second = listData.FirstOrDefault(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberoftestingplannedforayear.InternalName);
                        var third = listData.FirstOrDefault(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberoftestingunplannedfrompreviousyear.InternalName);

                        var resultOnshore = (first.OnshoreValue.HasValue && (second.OnshoreValue.HasValue || third.OnshoreValue.HasValue))
                            ? (first.OnshoreValue.Value != 0 && (((second.OnshoreValue ?? 0) + (third.OnshoreValue ?? 0)) != 0))
                                ? Math.Round((first.OnshoreValue.Value * (decimal)100 / ((second.OnshoreValue ?? 0) + (third.OnshoreValue ?? 0))), 3)
                                : 0
                            : 0;
                        var resultOffshore = (first.OffshoreValue.HasValue && (second.OffshoreValue.HasValue || third.OffshoreValue.HasValue))
                            ? (first.OffshoreValue.Value != 0 && (((second.OffshoreValue ?? 0) + (third.OffshoreValue ?? 0)) != 0))
                                ? Math.Round((first.OffshoreValue.Value * (decimal)100 / ((second.OffshoreValue ?? 0) + (third.OffshoreValue ?? 0))), 3)
                                : 0
                            : 0;

                        result.OnshoreValue = resultOnshore;
                        result.OffshoreValue = resultOffshore;

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceunplanned.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofaccumulativetestingcompleted.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberoftestingsunplannedforayear.InternalName, 100, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.PositiveMedicalSurveillanceResults.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpositivescases.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalatriskstaffincludedineachsurveillanceprogram.InternalName, 100, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.FitnesstoWorkAssessment.InternalName:
                        if (listData.Any(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.ActualNumberofstaffassessed.InternalName))
                        {
                            result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.ActualNumberofstaffassessed.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalstaffidentifiedtoundergomandatoryFTW.InternalName, 100, listData);
                        }
                        else
                        {
                            result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofactualFTWconducted.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofFTWplanned.InternalName, 100, listData);
                        }
                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.DrugTesting.InternalName:
                        if (listData.Any(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpersonneltested.InternalName))
                        {
                            result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpersonneltested.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.Plannedpopulation.InternalName, 100, listData);
                        }
                        else
                        {
                            result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.SubstanceMisuseTestingStafftested.InternalName,
                         Constant.Performance.Migration_SeedData.PerformanceIndicators.Nooftestingplanned.InternalName, 100, listData);
                        }

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.OccupationalHealthExposureMonitoringCompleted.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofexposuremonitoringconducted.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalnumberofmonitoringplanned.InternalName, 100, listData);

                        needUpdate = true;
                        break;
                    case Constant.Performance.Migration_SeedData.PerformanceIndicators.RatioOfHazardousWasteDisposed.InternalName:
                        result = GetData(Constant.Performance.Migration_SeedData.PerformanceIndicators.QuantityOfHazardousWasteDisposed.InternalName,
                            Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalHazardousWaste.InternalName, 1, listData);

                        needUpdate = true;
                        break;
                }

                if (needUpdate)
                    AssignDataAndUpdateUnitOfWork(unitOfWork, item, result);
            }
        }

        private static CentralMonthlyReportData RecalculatePercentageUnit(CentralMonthlyReportData data, int noOfRcdReportApproved)
        {
            if (noOfRcdReportApproved != 0)
            {
                var resultOnshore = Math.Round((data.OnshoreValue ?? 0) / noOfRcdReportApproved, 2);
                var resultOffshore = Math.Round((data.OffshoreValue ?? 0) / noOfRcdReportApproved, 2);

                return new CentralMonthlyReportData
                {
                    OnshoreValue = resultOnshore,
                    OffshoreValue = resultOffshore
                };
            }
            return new CentralMonthlyReportData
            {
                OnshoreValue = null,
                OffshoreValue = null
            };
        }

        /// <summary>
        /// Get Data: Fatal Accident Rate
        /// </summary>
        /// <param name="listData"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        private CentralMonthlyReportData GetDataFataAccidentRate(IPetronasUnitOfWork unitOfWork, IEnumerable<CentralMonthlyReportData> listData, int year, int month)
        {
            var first = GetTotalNumberofRecordableFatalCases(unitOfWork, year, month);
            var second = listData.FirstOrDefault(t => t.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal);
            var resultOnshore = second != null && first.OnshoreValue.HasValue && second.OnshoreValue.HasValue
                ? first.OnshoreValue.Value != 0 && second.OnshoreValue.Value != 0
                    ? Math.Round(first.OnshoreValue.Value * (decimal)1e8 / second.OnshoreValue.Value, 3)
                    : 0
                : 0;
            var resultOffshore = second != null && (first.OffshoreValue.HasValue && second.OffshoreValue.HasValue)
                ? first.OffshoreValue.Value != 0 && second.OffshoreValue.Value != 0
                    ? Math.Round(first.OffshoreValue.Value * (decimal)1e8 / second.OffshoreValue.Value, 3)
                    : 0
                : 0;
            return new CentralMonthlyReportData()
            {
                OnshoreValue = resultOnshore,
                OffshoreValue = resultOffshore
            };
        }

        /// <summary>
        /// Get Data
        /// </summary>
        /// <param name="firstField">first Field</param>
        /// <param name="secondField">second Field</param>
        /// <param name="multipleNo"> mutiple number</param>
        /// <param name="listData"></param>
        /// <returns></returns>
        private static CentralMonthlyReportData GetData(string firstField, string secondField, double multipleNo, List<CentralMonthlyReportData> listData)
        {
            var first = listData.Where(t => t.FieldName == firstField).Select(d => d).FirstOrDefault();
            var second = listData.Where(t => t.FieldName == secondField).Select(d => d).FirstOrDefault();

            var resultOnshore = second != null && (first != null && (first.OnshoreValue.HasValue && second.OnshoreValue.HasValue))
                ? first.OnshoreValue.Value != 0 && second.OnshoreValue.Value != 0
                    ? Math.Round((first.OnshoreValue.Value * (decimal)multipleNo / second.OnshoreValue.Value), 3)
                    : 0
                : 0;

            decimal offShoreValue = 0;
            if (first != null && second != null)
            {
                offShoreValue = (first.OffshoreValue.HasValue && second.OffshoreValue.HasValue)
                    ? first.OffshoreValue.Value != 0 && second.OffshoreValue.Value != 0
                        ? Math.Round((first.OffshoreValue.Value * (decimal)multipleNo / second.OffshoreValue.Value), 3)
                        : 0
                    : 0;
            }
            return new CentralMonthlyReportData()
            {
                OnshoreValue = resultOnshore,
                OffshoreValue = offShoreValue
            };
        }

        /// <summary>
        /// Get Total number of recordable fatal cases
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        private RCDMonthlyReportDataValue GetTotalNumberofRecordableFatalCases(IPetronasUnitOfWork unitOfWork, int year, int month)
        {
            decimal totalOnshore = 0, totalOffshore = 0;

            var rcdReportIds = unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(r => r.Status == Constant.Performance.PerformanceReportStatus.Approved && r.ReportingPeriodMonth == month && r.ReportingPeriodYear == year).Select(s => s.Id);

            if (!rcdReportIds.Any())
                return new RCDMonthlyReportDataValue()
                {
                    OnshoreValue = totalOnshore,
                    OffshoreValue = totalOffshore
                };
            var datas = unitOfWork.RCDMonthlyReportDataRepository.GetQuery()
                                  .Where(f => rcdReportIds.Contains(f.RCDMonthlyReportId) &&
                                             (f.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName ||
                                              f.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal))
                                  .OrderBy(o => o.InternalName)
                                  .Select(s => new
                                  {
                                      s.InternalName,
                                      OnshoreValue = (s.OnshoreSystemValue ?? 0) + (s.OnshoreValue ?? 0),
                                      OffshoreValue = (s.OffshoreSystemValue ?? 0) + (s.OffshoreValue ?? 0)
                                  }).ToList();

            totalOnshore =
                datas.Where(
                    t => t.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName)
                    .Sum(t => t.OnshoreValue) *
                datas.Where(
                    t => t.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal)
                    .Sum(t => t.OnshoreValue) / (decimal)1e8;

            totalOffshore =
                datas.Where(
                    t => t.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName)
                    .Sum(t => t.OffshoreValue) *
                datas.Where(
                    t => t.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal)
                    .Sum(t => t.OffshoreValue) / (decimal)1e8;

            return new RCDMonthlyReportDataValue
            {
                OnshoreValue = totalOnshore,
                OffshoreValue = totalOffshore
            };
        }

        /// <summary>
        /// Pre Commit UnitOfWork
        /// </summary>
        /// <param name="item"></param>
        /// <param name="result"></param>
        private void AssignDataAndUpdateUnitOfWork(IPetronasUnitOfWork unitOfWork, CentralMonthlyReportData item,
            CentralMonthlyReportData result)
        {
            item.OnshoreValue = result.OnshoreValue;
            item.OffshoreValue = result.OffshoreValue;

            unitOfWork.CentralMonthlyReportDataRepository.Update(item);
        }

    }


}
