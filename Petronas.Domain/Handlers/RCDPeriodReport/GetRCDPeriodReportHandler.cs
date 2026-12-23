using System;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RCDPeriodReport;
using Petronas.Domain.ViewModel.RCDPeriodReport;
using System.Collections.Generic;
using System.Linq;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using Petronas.Core.Common;
using System.Data.Entity;

namespace Petronas.Domain.Handlers.RCDPeriodReport
{
    public class GetRCDPeriodReportHandler : BaseHandler, ICommandHandler<GetRCDPeriodReportCommand, RCDPeriodReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;


        public GetRCDPeriodReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public RCDPeriodReportViewModel Execute(GetRCDPeriodReportCommand request)
        {
            throw new NotImplementedException();
        }

        #region Declarations

        private Dictionary<string, RCDPeriodDataValue> _periodData;

        private int[][] quarter =
        {
            new int[] { 1, 2, 3 },
            new int[] { 4, 5, 6 },
            new int[] { 7, 8, 9 },
            new int[] { 10, 11, 12 }
        };
        private int[] targetMonths = {};

        #endregion

        #region Public Method

        public async Task<RCDPeriodReportViewModel> ExecuteAsync(GetRCDPeriodReportCommand command)
        {
            // Get Data for ReportTempate
            //var performanceHelper = new PerformanceHelper(unitOfWork, null);
            var monthlyReport = await unitOfWork.RCDMonthlyReportRepository.GetByIdAsync(command.RCDMonthlyReportId);
            command.Month = monthlyReport.ReportingPeriodMonth;
            command.Year = monthlyReport.ReportingPeriodYear;

            //Todo: 
            //performanceHelper.HavePermission(monthlyReport.LocationId)
            var location = await unitOfWork.MDLocationRepository.GetByIdAsync(monthlyReport.LocationId);
            if (location == null)
            {
                return new RCDPeriodReportViewModel();
            }

            var result = new RCDPeriodReportViewModel
            {
                Id = command.RCDMonthlyReportId,
                LocationId = monthlyReport.LocationId,
                LocationName = location.Name,
                LocationType = location.IsOnShore.HasValue ? (location.IsOnShore.Value ? Constant.Performance.LocationTypeOfShore.OnShore : Constant.Performance.LocationTypeOfShore.OffShore) : string.Empty,
                ReportingPeriodMonth = command.Month,
                ReportingPeriodYear = command.Year,
                MdEnterpriseId = monthlyReport.MDEnterpriseId
            };

            var items = new List<Model.Entities.RCDMonthlyReport>();
            if (command.Period == "quarterly")
            {
                switch (command.Month)
                {
                    case 1:
                    case 2:
                    case 3:
                        targetMonths = quarter[0];
                        result.Quarter = 1;
                        break;
                    case 4:
                    case 5:
                    case 6:
                        targetMonths = quarter[1];
                        result.Quarter = 2;
                        break;
                    case 7:
                    case 8:
                    case 9:
                        targetMonths = quarter[2];
                        result.Quarter = 3;
                        break;
                    case 10:
                    case 11:
                    case 12:
                        targetMonths = quarter[3];
                        result.Quarter = 4;
                        break;
                }
                result.ReportNo = string.Format("{0}-{1}-{2}-Q{3}", "QTR", result.LocationName, command.Year, result.Quarter);
                var month1 = targetMonths[0];
                var month2 = targetMonths[1];
                var month3 = targetMonths[2];
                items = await
               unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(
                   m =>
                       (m.ReportingPeriodMonth == month1 || m.ReportingPeriodMonth == month2 ||
                       m.ReportingPeriodMonth == month3) && m.ReportingPeriodYear == command.Year && m.LocationId == monthlyReport.LocationId && m.MDEnterpriseId == monthlyReport.MDEnterpriseId).
                       OrderBy(m => m.ReportingPeriodMonth).ToListAsync();
            }
            else
            {
                targetMonths = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
                result.ReportNo = string.Format("{0}-{1}-{2}", "YEARLY", result.LocationName, command.Year);
                items = await
              unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(
                  m => m.ReportingPeriodYear == command.Year && m.LocationId == monthlyReport.LocationId && m.MDEnterpriseId == monthlyReport.MDEnterpriseId).
                      OrderBy(m => m.ReportingPeriodMonth).ToListAsync();
            }
            if (items.Count > 0)
            {
                // Get Data for Period data (recalculate data)
                GetDataPeriod(items.Select(s => s.Id).ToList(), monthlyReport.MDEnterpriseId);
                // Report  Info
                if (items[0].RCDMonthlyReportSection != null)
                {
                    var rcdMonthlyReportSection = items[0].RCDMonthlyReportSection.OrderBy(f => f.SequenceNo);
                    if (rcdMonthlyReportSection.Any())
                    {
                        // Get ReportSection Info
                        result.RCDPeriodReportSectionViewModels = new List<RCDPeriodReportSectionViewModel>();
                        foreach (var section in rcdMonthlyReportSection)
                        {
                            RCDPeriodReportSectionViewModel RCDPeriodReportSectionViewModel = new RCDPeriodReportSectionViewModel
                            {
                                Name = section.Name,
                                Description = section.Description,
                                SequenceNo = section.SequenceNo
                            };
                            // Get ReportSubSection Info
                            if (section.RCDMonthlyReportSubSection != null && section.Name == command.sectionName)
                            {
                                var rcdMonthlyReportSubSections = section.RCDMonthlyReportSubSection.OrderBy(f => f.SequenceNo);
                                RCDPeriodReportSectionViewModel.RCDPeriodReportSubSectionViewModels = new List<RCDPeriodReportSubSectionViewModel>();

                                foreach (var subSection in rcdMonthlyReportSubSections)
                                {
                                    RCDPeriodReportSubSectionViewModel RCDPeriodReportSubSectionViewModel =
                                            new RCDPeriodReportSubSectionViewModel
                                            {
                                                Id = subSection.Id,
                                                Name = subSection.Name,
                                                Description = subSection.Description,
                                                SequenceNo = subSection.SequenceNo,
                                                IsManHours = subSection.IsManHours ?? false
                                            };
                                    // Get ReportData
                                    RCDPeriodReportSubSectionViewModel.RCDPeriodReportDataViewModels = new List<RCDPeriodReportDataViewModel>();
                                    var dataCollection = subSection.RCDMonthlyReportData.OrderBy(f => f.SequenceNo).ThenBy(f => f.DisplayName);
                                    foreach (var data in dataCollection)
                                    {
                                        var dataItem = new RCDPeriodReportDataViewModel();
                                        dataItem.InternalName = data.InternalName;
                                        dataItem.DisplayName = data.DisplayName;
                                        dataItem.HasContractor = data.HasContractor;
                                        dataItem.HasAvailableTooltip = data.HasAvailableTooltip;
                                        dataItem.Tooltip = data.Tooltip;
                                        dataItem.OtherTooltip = data.OtherTooltip;
                                        dataItem.HasDisplaySameRow = data.HasDisplaySameRow;
                                        dataItem.SequenceNo = data.SequenceNo;
                                        dataItem.DataType = data.DataType;
                                        dataItem.OffshoreValues = new List<decimal>();
                                        dataItem.OnshoreValues = new List<decimal>();
                                        foreach (var month in targetMonths)
                                        {
                                            var offshore = (items.FirstOrDefault(m => m.ReportingPeriodMonth == month) != null) ?
                                                            GetReportValue(items, month, section, subSection, data, (data.HasSystemValue.HasValue && data.HasSystemValue.Value), true) : (decimal?)0;
                                            var onshore = (items.FirstOrDefault(m => m.ReportingPeriodMonth == month) != null) ?
                                                            GetReportValue(items, month, section, subSection, data, (data.HasSystemValue.HasValue && data.HasSystemValue.Value), false) : (decimal?)0;
                                            dataItem.OffshoreValues.Add(offshore.HasValue ? offshore.Value : 0);
                                            dataItem.OnshoreValues.Add(onshore.HasValue ? onshore.Value : 0);
                                        }
                                        dataItem.IsDeleted = data.IsDeleted;
                                        ReCalculateValueForTotal(dataItem, data.InternalName);
                                        RCDPeriodReportSubSectionViewModel.RCDPeriodReportDataViewModels.Add(dataItem);
                                    }
                                    RCDPeriodReportSectionViewModel.RCDPeriodReportSubSectionViewModels.Add(RCDPeriodReportSubSectionViewModel);
                                }
                            }
                            result.RCDPeriodReportSectionViewModels.Add(RCDPeriodReportSectionViewModel);
                        }
                    }
                }
                return result;
            }
            return new RCDPeriodReportViewModel();
        }

        #endregion

        #region Private Method

        private void ReCalculateValueForTotal(RCDPeriodReportDataViewModel dataItem, string fieldNeedToRecalculate)
        {
            switch (fieldNeedToRecalculate)
            {
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageAndTotalVolume.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofGrievanceCasesClosed.InternalName:
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofInspectionCompletedPlannedasperPRBI.InternalName:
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
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.SCECorrectiveMaintenanceOverdueOverdue.InternalName:
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.SCEPreventiveMaintenanceOverdueOverdue.InternalName:
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofTrainingOverdueforHSECriticalPosition.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.UnstaffedHSECriticalPosition.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofTrainingOverdueforHSECriticalPosition.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsHealthiness.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.OperatingProcedureReviewedvsScheduled.InternalName:
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillance.InternalName:
                    UpdateAverageValue(dataItem);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.CriticalBehaviourCompliance.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofCriticalBehaviour.InternalName,
                                             Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofObservation.InternalName, 1);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseFrequencyTRCF.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseTRC.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, (decimal)1e6);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryFrequencyLTIF.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryLTI.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, (decimal)1e6);
                    break;
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofSCPM.InternalName:
                //    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofSafetyCriticalPreventiveMaintenanceSCPMOverdue.InternalName,
                //                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalSCPMworkorder.InternalName, 100);
                //    break;
                //case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofSCCMOverdue.InternalName:
                //    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofSafetyCriticalCorrectiveMaintenanceSCCMOverdue.InternalName,
                //                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalSCCMworkorder.InternalName, 100);
                //break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalVehicleAccidentRate.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofFatalVehiclesAccidents.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, (decimal)1e6);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.SeriousVehicleAccidentRateSVAR.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofSeriousVehicleAccidents.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, (decimal)1e6);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalVehicleAccidentRate.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofVehicleAccidents.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalDistanceDrivenkm.InternalName, (decimal)1e6);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessFrequency.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessTROI.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal, (decimal)1e6);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceplanned.InternalName:
                    dataItem.OnshoreValueTotal = 0;
                    dataItem.OffshoreValueTotal = 0;
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceunplanned.InternalName:
                    dataItem.OnshoreValueTotal = 0;
                    dataItem.OffshoreValueTotal = 0;
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.PositiveMedicalSurveillanceResults.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpositivescases.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalatriskstaffincludedineachsurveillanceprogram.InternalName, 100);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.FitnesstoWorkAssessment.InternalName:
                    if (_periodData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.ActualNumberofstaffassessed.InternalName))
                    {
                        ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.ActualNumberofstaffassessed.InternalName,
                                    Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalstaffidentifiedtoundergomandatoryFTW.InternalName, 100);
                    }
                    else
                    {
                        ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofactualFTWconducted.InternalName,
                                    Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofFTWplanned.InternalName, 100);
                    }
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.DrugTesting.InternalName:
                    if (_periodData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpersonneltested.InternalName))
                    {
                        ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofpersonneltested.InternalName,
                                     Constant.Performance.Migration_SeedData.PerformanceIndicators.Plannedpopulation.InternalName, 100);
                    }
                    else
                    {
                        ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.SubstanceMisuseTestingStafftested.InternalName,
                                    Constant.Performance.Migration_SeedData.PerformanceIndicators.Nooftestingplanned.InternalName, 100);
                    }
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.OccupationalHealthExposureMonitoringCompleted.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberofexposuremonitoringconducted.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalnumberofmonitoringplanned.InternalName, 100);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.RatioOfHazardousWasteDisposed.InternalName:
                    ReCalculateValue(dataItem, Constant.Performance.Migration_SeedData.PerformanceIndicators.QuantityOfHazardousWasteDisposed.InternalName,
                                Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalHazardousWaste.InternalName, 1);
                    break;
                case Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName:
                    ReCalculateFatalAccidentRateValue(dataItem);
                    break;
                default:
                    dataItem.OnshoreValueTotal = Math.Round(dataItem.OnshoreValues.Sum(), 3);
                    dataItem.OffshoreValueTotal = Math.Round(dataItem.OffshoreValues.Sum(), 3);
                    break;
            }
        }

        /// <summary>
        /// Res the calculate value.
        /// </summary>
        /// <param name="dataItem">The data item.</param>
        /// <param name="field1">The field1.</param>
        /// <param name="field2">The field2.</param>
        /// <param name="addedValue">The added value.</param>
        /// <param name="field3">The field3.</param>
        private void ReCalculateValue(RCDPeriodReportDataViewModel dataItem, string field1, string field2, decimal addedValue, string field3 = "")
        {
            if (_periodData == null) return;
            RCDPeriodDataValue field1Value = _periodData.ContainsKey(field1) ? _periodData[field1] : new RCDPeriodDataValue();
            RCDPeriodDataValue field2Value = new RCDPeriodDataValue();

            if (string.IsNullOrEmpty(field3))
            {
                field2Value = _periodData[field2];
            }
            else
            {
                field2Value.OnShoreValue = _periodData[field2].OnShoreValue + _periodData[field3].OnShoreValue;
                field2Value.OffShoreValue = _periodData[field2].OffShoreValue + _periodData[field3].OffShoreValue;
            }

            dataItem.OnshoreValueTotal = (decimal)Math.Round((double)((field1Value.OnShoreValue.HasValue && field2Value.OnShoreValue.HasValue && field2Value.OnShoreValue > 0) ? (field1Value.OnShoreValue.Value / field2Value.OnShoreValue.Value) * addedValue : 0), 3);
            dataItem.OffshoreValueTotal = (decimal)Math.Round((double)((field1Value.OffShoreValue.HasValue && field2Value.OffShoreValue.HasValue && field2Value.OffShoreValue > 0) ? (field1Value.OffShoreValue.Value / field2Value.OffShoreValue.Value) * addedValue : 0), 3);
        }

        private void ReCalculateFatalAccidentRateValue(RCDPeriodReportDataViewModel dataItem)
        {
            // OnshoreValueTotal
            decimal totalNumberofRecordableFatalCasesOnshore = 0;
            decimal totalOnshore = 0;
            foreach (var value in dataItem.OnshoreValues)
            {
                totalOnshore += value;
                if (dataItem.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal)
                {
                    totalNumberofRecordableFatalCasesOnshore += value * value / (decimal)1e8;
                }
            }
            dataItem.OnshoreValueTotal = totalOnshore != 0 ? Math.Round(totalNumberofRecordableFatalCasesOnshore * (decimal)1e8 / totalOnshore, 3) : 0;

            // OffshoreValueTotal
            decimal totalNumberofRecordableFatalCasesOffshore = 0;
            decimal totalOffshore = 0;
            foreach (var value in dataItem.OffshoreValues)
            {
                totalOffshore += value;
                if (dataItem.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal)
                {
                    totalNumberofRecordableFatalCasesOffshore += value * value / (decimal)1e8;
                }
            }
            dataItem.OffshoreValueTotal = totalOffshore != 0 ? Math.Round(totalNumberofRecordableFatalCasesOffshore * (decimal)1e8 / totalOffshore, 3) : 0;
        }

        /// <summary>
        /// Gets the data quarterly.
        /// </summary>
        /// <param name="rcdReports">The RCD reports.</param>
        /// <param name="MdEnterpriseId">The tenant identifier.</param>
        private void GetDataPeriod(List<Guid> rcdReports, Guid MdEnterpriseId)
        {
            _periodData = (from data in unitOfWork.RCDMonthlyReportDataRepository.GetQueryWithDeleted()
                           where rcdReports.Contains(data.RCDMonthlyReportId)
                           group data by data.InternalName
                                  into g
                           select new
                           {
                               InternalName = g.Key,
                               OnShoreValue = g.Sum(v => v.OnshoreValue ?? 0) + g.Sum(v => v.OnshoreSystemValue ?? 0),
                               OffShoreValue = g.Sum(v => v.OffshoreValue ?? 0) + g.Sum(v => v.OffshoreSystemValue ?? 0),
                           }).ToDictionary(d => d.InternalName, d => new RCDPeriodDataValue
                           {
                               OnShoreValue = d.OnShoreValue,
                               OffShoreValue = d.OffShoreValue
                           });
        }

        /// <summary>
        /// Gets the report value.
        /// </summary>
        /// <param name="items">The items.</param>
        /// <param name="month">The month.</param>
        /// <param name="section">The section.</param>
        /// <param name="subSection">The sub section.</param>
        /// <param name="data">The data.</param>
        /// <param name="isSystem">if set to <c>true</c> [is system].</param>
        /// <param name="isOffshore">if set to <c>true</c> [is offshore].</param>
        /// <returns>System.Nullable&lt;System.Decimal&gt;.</returns>
        private static decimal? GetReportValue(List<Model.Entities.RCDMonthlyReport> items, int month, RCDMonthlyReportSection section, RCDMonthlyReportSubSection subSection, RCDMonthlyReportData data, bool isSystem, bool isOffshore)
        {
            if (isSystem)
            {
                if (isOffshore)
                {
                    var result = items.FirstOrDefault(m => m.ReportingPeriodMonth == month)
                        .RCDMonthlyReportSection.FirstOrDefault(m => m.Name == section.Name)
                        .RCDMonthlyReportSubSection.FirstOrDefault(m => m.Name == subSection.Name)
                        .RCDMonthlyReportData.Where(m => m.InternalName == data.InternalName).Select(m => m.OffshoreSystemValue).FirstOrDefault();
                    return result.HasValue ? result.Value : 0;
                }
                else
                {
                    var result = items.FirstOrDefault(m => m.ReportingPeriodMonth == month)
                        .RCDMonthlyReportSection.FirstOrDefault(m => m.Name == section.Name)
                        .RCDMonthlyReportSubSection.FirstOrDefault(m => m.Name == subSection.Name)
                        .RCDMonthlyReportData.Where(m => m.InternalName == data.InternalName).Select(m => m.OnshoreSystemValue).FirstOrDefault();
                    return result.HasValue ? result.Value : 0;
                }

            }
            else
            {
                if (isOffshore)
                {
                    var result = items.FirstOrDefault(m => m.ReportingPeriodMonth == month)
                        .RCDMonthlyReportSection.FirstOrDefault(m => m.Name == section.Name)
                        .RCDMonthlyReportSubSection.FirstOrDefault(m => m.Name == subSection.Name)
                        .RCDMonthlyReportData.Where(m => m.InternalName == data.InternalName).Select(m => m.OffshoreValue).FirstOrDefault();
                    return result.HasValue ? result.Value : 0;
                }
                else
                {
                    var result = items.FirstOrDefault(m => m.ReportingPeriodMonth == month)
                        .RCDMonthlyReportSection.FirstOrDefault(m => m.Name == section.Name)
                        .RCDMonthlyReportSubSection.FirstOrDefault(m => m.Name == subSection.Name)
                        .RCDMonthlyReportData.Where(m => m.InternalName == data.InternalName).Select(m => m.OnshoreValue).FirstOrDefault();
                    return result.HasValue ? result.Value : 0;
                }
            }
        }

        private void UpdateAverageValue(RCDPeriodReportDataViewModel dataItem)
        {
            if (_periodData == null) return;
            var data = _periodData[dataItem.InternalName];
            dataItem.OnshoreValueTotal = Math.Round((data.OnShoreValue ?? 0) / targetMonths.Length, 2);
            dataItem.OffshoreValueTotal = Math.Round((data.OffShoreValue ?? 0) / targetMonths.Length, 2);
        }
        #endregion
    }

    public class RCDPeriodDataValue
    {
        public decimal? OnShoreValue { get; set; }

        public decimal? OffShoreValue { get; set; }
    }
}

