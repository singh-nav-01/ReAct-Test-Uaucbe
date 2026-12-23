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
using Petronas.Domain.Commands.FacilityMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;

namespace Petronas.Domain.Handlers.FacilityMonthlyReport
{
    public class FacilityMonthlyReportReadHandler : BaseHandler, ICommandHandler<FacilityMonthlyReportReadCommand, FacilityMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        private Dictionary<string, decimal> _integrationData;
        private decimal? _totalManHourWorked;
        private bool? _isTotalManHourNotAvail;
        public FacilityMonthlyReportReadHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public FacilityMonthlyReportViewModel Execute(FacilityMonthlyReportReadCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<FacilityMonthlyReportViewModel> ExecuteAsync(FacilityMonthlyReportReadCommand command)
        {
            _integrationData = new Dictionary<string, decimal>();

            var result = await GetViewModel(command);

            result.CanRevert = CanRevertReport(result);

            var item = await unitOfWork.FacilityMonthlyReportRepository.GetByIdAsync(command.Id);
            result.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsFacilityReport(_componentContext, unitOfWork, item);

            return result;
        }

        private decimal? GetIntegrationValue(string internalName, decimal? currentSystemValue, out bool isNotAvail)
        {
            isNotAvail = false;
            decimal? value = null;
            if (_integrationData.ContainsKey(internalName))
            {
                value = _integrationData[internalName];
            }
            else
            {
                if (_isTotalManHourNotAvail != true)
                {
                    switch (internalName)
                    {
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseFrequencyTRCF.InternalName:
                            if (_totalManHourWorked > 0 && _integrationData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseTRC.InternalName))
                            {
                                value = ((_integrationData[Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableCaseTRC.InternalName] * (decimal)1e6) / _totalManHourWorked);
                            }
                            else
                            {
                                isNotAvail = true;
                            }
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryFrequencyLTIF.InternalName:
                            if (_totalManHourWorked > 0 && _integrationData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryLTI.InternalName))
                            {
                                value = ((_integrationData[Constant.Performance.Migration_SeedData.PerformanceIndicators.LostTimeInjuryLTI.InternalName] * (decimal)1e6) / _totalManHourWorked);
                            }
                            else
                            {
                                isNotAvail = true;
                            }
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate.InternalName:
                            if (_totalManHourWorked > 0 && _integrationData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofRecordableFatalCases))
                            {
                                value = ((_integrationData[Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalNumberofRecordableFatalCases] * (decimal)1e8) / _totalManHourWorked);
                            }
                            else
                            {
                                isNotAvail = true;
                            }
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessFrequency.InternalName:
                            if (_totalManHourWorked > 0 && _integrationData.ContainsKey(Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessTROI.InternalName))
                            {
                                value = ((_integrationData[Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessTROI.InternalName] * (decimal)1e6) / _totalManHourWorked);
                            }
                            else
                            {
                                isNotAvail = true;
                            }
                            break;
                        default:
                            value = currentSystemValue;
                            break;
                    }
                }

            }

            return value;
        }

        private decimal GetNumberofaccumulativetestingcompletedPrivousMonth(Guid mdEnterpriseId, Guid locationId, int month,
           int year)
        {
            decimal total = 0;
            var previousReportDate = new DateTime(year, month, 1);
            var _month = previousReportDate.AddMonths(-1).Month;
            var _year = previousReportDate.AddMonths(-1).Year;

            var previousReportId = unitOfWork.FacilityMonthlyReportRepository.GetQuery()
                .Where(t =>
                    t.LocationId == locationId && t.ReportingPeriodMonth == _month && t.ReportingPeriodYear == _year)
                .Select(t => t.Id).FirstOrDefault();
            if (previousReportId != Guid.Empty)
            {
                var facilityData = unitOfWork.FacilityMonthlyReportDataRepository.GetQuery().FirstOrDefault(t =>
                    t.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators
                        .Numberofaccumulativetestingcompleted.InternalName &&
                    t.FacilityMonthlyReportId == previousReportId);

                if (facilityData != null)
                {
                    total = (facilityData.Value ?? 0) + (facilityData.SystemValue ?? 0);
                }
            }

            //var facilityData = _unitOfWork.FacilityMonthlyReportDataRepository.GetQuery()
            //                   .Where(f => f.MdEnterpriseId == MdEnterpriseId && !f.IsDeleted
            //                   && f.FacilityMonthlyReportSubSection.FacilityMonthlyReportSection.FacilityMonthlyReport.LocationId == locationId
            //                   && f.FacilityMonthlyReportSubSection.FacilityMonthlyReportSection.FacilityMonthlyReport.ReportingPeriodMonth == _month
            //                   && f.FacilityMonthlyReportSubSection.FacilityMonthlyReportSection.FacilityMonthlyReport.ReportingPeriodYear == _year).FirstOrDefault(s => s.InternalName == Constants.Performance.Migration_SeedData.PerformanceIndicators.Numberofaccumulativetestingcompleted.InternalName);



            return total;
        }

        //private List<SubWorkflowMonthlyReportItem> GetNewSubWorkflowData(Core.UserContext context, Guid reportId)
        //{
        //    return _unitOfWork.ReportWorkflowInstanceReferenceRepository.GetQuery(context).Where(t => t.ReferenceId == reportId)
        //        .Select(t => new SubWorkflowMonthlyReportItem
        //        {
        //            WorkflowInstanceId = t.WorkflowInstanceId,
        //            Status = t.Status,
        //            Type = t.Type
        //        }).ToList();

        //}
        private bool CanRevertReport(FacilityMonthlyReportViewModel report)
        {
            // Only able to revert when report is reviewed
            // Current user is RCD Approver
            // and RCD report is not Approved
            if (report.Status == Constant.Performance.PerformanceReportStatus.Reviewed)
            {
                if (_signInManager.CurrentUser.ListUserRoles.Any(t => t.Contains(Constant.UserRole.OPUApprover)))
                {
                    // Get Location of RCD Report
                    var rcdLocationId = unitOfWork.MDLocationRepository.GetQuery().Where(d => d.MDEnterpriseId == report.MdEnterpriseId
                    && d.LocationType.Name == Constant.LocationType.Root).Select(t => t.Id).FirstOrDefault();

                    var rcdReportStatus = unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(t => t.LocationId == rcdLocationId
                    && t.ReportingPeriodMonth == report.ReportingPeriodMonth && t.ReportingPeriodYear == report.ReportingPeriodYear)
                    .Select(t => t.Status).FirstOrDefault();

                    return string.IsNullOrEmpty(rcdReportStatus) || rcdReportStatus != Constant.Performance.PerformanceReportStatus.Approved;
                }
            }

            return false;
        }


        private async Task<FacilityMonthlyReportViewModel> GetViewModel(FacilityMonthlyReportReadCommand command)
        {
            var viewModel = await unitOfWork.FacilityMonthlyReportRepository.GetQuery()
                .Where(t => t.Id == command.Id)
                .Select(item => new FacilityMonthlyReportViewModel
                {
                    Id = item.Id,
                    FacilityMonthlyReportTemplateId = item.FacilityMonthlyReportTemplateId,
                    ReportNo = item.ReportNo,
                    ReportingPeriodMonth = item.ReportingPeriodMonth,
                    ReportingPeriodYear = item.ReportingPeriodYear,
                    Status = item.Status,
                    CreatedBy = item.InsertedBy.DisplayName,
                    // ActionBy = GetActionByUser(item.SubmitedBy, item.RevertedBy, item.VerifiedBy, item.Status),
                    InsertedBy = item.InsertedBy.DisplayName,
                    InsertedAt = item.InsertedAt,
                    UpdatedBy = item.UpdatedBy.DisplayName,
                    UpdatedAt = item.UpdatedAt,
                    MdEnterpriseId = item.MDEnterpriseId,
                    WorkflowInstanceId = item.WorkflowInstanceId,
                    //Numberofaccumulativetestingcompleted = GetNumberofaccumulativetestingcompletedPrivousMonth(item.MdEnterpriseId.Value, item.LocationId, item.ReportingPeriodMonth, item.ReportingPeriodYear),
                    LocationId = item.LocationId,
                    Remark = item.Remark,
                    PsmRemark = item.PsmRemark,
                    LocationName = item.Location.Name,
                    LocationType = item.Location.LocationType.Name,
                    ReportSectionViewModel = item.FacilityMonthlyReportSection.
                    Where(f => !f.IsDeleted)
                    .OrderBy(f => f.SequenceNo)
                    .Select(section => new FacilityMonthlyReportSectionViewModel
                    {
                        Id = section.Id,
                        FacilityMonthlyReportId = section.FacilityMonthlyReportId,
                        Name = section.Name,
                        Description = section.Description,
                        SequenceNo = section.SequenceNo,
                        Remark = item.Remark,
                        PsmRemark = item.PsmRemark,
                        ReportSubSectionViewModels = section.FacilityMonthlyReportSubSection.
                        Where(f => !f.IsDeleted).
                        OrderBy(f => f.SequenceNo)
                        .Select(subSection => new FacilityMonthlyReportSubSectionViewModel
                        {
                            Id = subSection.Id,
                            FacilityMonthlyReportSectionId = subSection.FacilityMonthlyReportSectionId,
                            Name = subSection.Name,
                            Description = subSection.Description,
                            SequenceNo = subSection.SequenceNo,
                            ReportDataViewModels = subSection.FacilityMonthlyReportData
                            .OrderBy(f => f.SequenceNo)
                            .ThenBy(f => f.DisplayName)
                            .Select(data => new FacilityMonthlyReportDataViewModel
                            {
                                FacilityMonthlyReportSubSectionId = data.FacilityMonthlyReportSubSectionId,
                                Id = data.Id,
                                InternalName = data.InternalName,
                                DisplayName = data.DisplayName,
                                SequenceNo = data.SequenceNo,
                                DataType = data.DataType,
                                MaxLength = data.MaxLength,
                                IsRequired = data.IsRequired,
                                Value = data.Value,
                                IsReadyForReview = data.IsReadyForReview,
                                IsReadyForApprove = data.IsReadyForApprove,
                                IsReverted = data.IsReverted,
                                HasCompany = data.HasCompany,
                                HasContractor = data.HasContractor,
                                HasDisplaySameRow = data.HasDisplaySameRow,
                                HasTotal = data.HasTotal,
                                HasSystemValue = data.HasSystemValue,
                                IsSystemValueLableField = data.IsSystemValueLableField,

                                SystemValueWebService = data.SystemValueWebService,
                                HasAvailableTooltip = data.HasAvailableTooltip,
                                Tooltip = data.Tooltip,
                                OtherTooltip = data.OtherTooltip,
                                IsNotAvailable = data.IsNotAvailable,
                                IsDeleted = data.IsDeleted,
                                PIRemark = data.PIRemark,
                                UpdatedAt = data.UpdatedAt,
                            })
                        })
                    })
                }).FirstOrDefaultAsync();

            CaculateFacilityData(viewModel);

            viewModel.Numberofaccumulativetestingcompleted = GetNumberofaccumulativetestingcompletedPrivousMonth(viewModel.MdEnterpriseId, viewModel.LocationId, viewModel.ReportingPeriodMonth, viewModel.ReportingPeriodYear);


            return viewModel;
        }

        private void CaculateFacilityData(FacilityMonthlyReportViewModel viewModel)
        {
            if (viewModel != null)
            {
                var listFacilityDataViewModels = viewModel.ReportSectionViewModel
                    .SelectMany(t => t.ReportSubSectionViewModels.
                        SelectMany(d => d.ReportDataViewModels)).ToList();

                foreach (var data in listFacilityDataViewModels)
                {
                    if (data.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal)
                    {
                        _isTotalManHourNotAvail = data.IsNotAvailable;
                        if (data.IsNotAvailable.HasValue && data.IsNotAvailable.Value)
                        {
                            _totalManHourWorked = null;
                        }
                        else
                        {
                            _totalManHourWorked = data.SystemValue ?? 0 + data.Value ?? 0;
                        }
                    }

                    bool isNotAvail = false;
                    data.IsNotAvailable = isNotAvail ? true : data.IsNotAvailable;
                    //facilityMonthlyReportDataItem.RemarkPlaceHolder = dataTemplate.ContainsKey(data.InternalName) ? dataTemplate[data.InternalName] : string.Empty;

                    switch (data.InternalName)
                    {
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalRecordableOccupationalIllnessFrequency.InternalName:
                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoOfTROIStaff.InternalName,
                               Constant.Performance.Migration_SeedData.PerformanceIndicators.NoOfTROIContractor.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.HSEMandatoryTraining.InternalName:
                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofstaffcompletedHSEMandatoryTraining.InternalName,
                               Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofstaffidentifiedtoattendplannedHSEMandatoryTraining.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.EmergencyDrillsExercises.InternalName:
                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofactualemergengydrillsexerciseconducted.InternalName,
                              Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofemergencydrillsexerciseplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofGrievanceCasesClosed.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofgrievancecaseclosed.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofgrievancecasereceived.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.OperatingProcedureReviewedvsScheduled.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofactualOPreviewedrevisedcummulatedfortheyear.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofplannedOPreviewedrevisedcummulatedfortheyear.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.ProcessSafetyInformationOverdueforReview.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofPSIdocumentoverviewforreview.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofplannedPSIdocumentfortheyear.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofInspectionCompletedPlannedasperPRBI.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofSCEinspectioncompleted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofSCEinspectionplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.NumberofTrainingOverdueforHSECriticalPosition.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofoverduetrainingforpersonnelinHSECriticalPosition.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalnooftrainingforpersonnelinHSECriticalPosition.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.EmergencyResponseDrillExerciserelatedtoMAH.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofemergencydrillsExerciseconductedinthequarterfromdrilllogrecordbasedonMAH.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofemergencydrillsexerciseplannedinthequarterbasedonMAH.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.UnstaffedHSECriticalPosition.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofunstaffedHSECriticalPositions.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalnoHSECriticalPositionsasdefinedintheHSECriticalPositionsGuideline.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PrimaryWellBarrierFailure.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.PrimaryWellBarrierFailureNoofcummulatedfailure.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.PrimaryWellBarrierFailureNoofcummulatedwellsdrilledandworkover.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.FailureofaSecondaryWellBarrierElement.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedinitialverificationfailure.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedwellsdrilledandworkover.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageofWellControlCertificationCompliance.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofstaffwithoutrequiredwellcontrolcertification.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalkeypersonnel.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellBarrierVerification.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofcummulatedbarrierverificationreport.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofcummulatedwellsdrilledandworkover.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsHealthiness.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofhealtystring.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalstring.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsPreventiveMaintenance.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsPreventiveMaintenancePMNoofstrategyexecuted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsPreventiveMaintenancePMNoinitiativesdeveloped.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsCorrectiveMaintenance.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsCorrectiveMaintenanceCMNoofstrategyexecuted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.WellsCorrectiveMaintenanceCMNoinitiativesdeveloped.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceNoise.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofriskedstaffundergomedicalsurveillancefornoise.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofnoisemedicalsurveillanceplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.MedicalSurveillanceChemical.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofriskedstaffundergomedicalsurveillanceforchemical.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofchemicalmedicalsurveillanceplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PositiveMedicalSurveillanceResultsNoise.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofstaffpositivemedicalsurveillancefornoise.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofnoisemedicalsurveillancecompleted.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PositiveMedicalSurveillanceResultsChemical.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofstaffpositivemedicalsurveillanceforchemical.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofchemicalmedicalsurveillanceconducted.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.FitnesstoWorkAssessment.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofactualFTWconducted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofFTWplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.DrugTesting.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.SubstanceMisuseTestingStafftested.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Nooftestingplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.IndustrialHygieneExposureMonitoringCompleted.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Noofexposuremonitoringconducted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalnoofmonitoringplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.OverExposuretoHealthHazardsfromIndustrialHygieneExposureMonitoring.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoOverExposuretoHealthHazardsFromIHExposureMonitoring.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofPEMsamples.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.HealthRiskAssessmentConducted.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofHRAconducted.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.NoofHRAplanned.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.PercentageAndTotalVolume.InternalName:

                            PerformanceHelper.CalculateSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Quantityofwaterreusedrecyclem3.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalfreshwaterdemandm3.InternalName, listFacilityDataViewModels, data);
                            break;

                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalVolumeofWaterRecylced.InternalName:
                            PerformanceHelper.CalculateTotalSystemFieldForRead(Constant.Performance.Migration_SeedData.PerformanceIndicators.Quantityofwaterreusedrecyclem3.InternalName,
                           Constant.Performance.Migration_SeedData.PerformanceIndicators.Totalfreshwaterdemandm3.InternalName, listFacilityDataViewModels, data);
                            break;
                        case Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalGHGemission.InternalName:
                            data.SystemValue = PerformanceHelper.TotalGHGemissionForRead(listFacilityDataViewModels);
                            break;
                        default:
                            data.SystemValue = viewModel.Status != "Reviewed" ? GetIntegrationValue(data.InternalName, data.SystemValue, out isNotAvail) : data.SystemValue;
                            break;
                    }
                }
            }
        }
    }
}