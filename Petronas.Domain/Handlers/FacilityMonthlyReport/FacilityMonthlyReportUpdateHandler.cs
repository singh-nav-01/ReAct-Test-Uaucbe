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
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;

namespace Petronas.Domain.Handlers.FacilityMonthlyReport
{
    public class FacilityMonthlyReportUpdateHandler : BaseHandler, ICommandHandler<FacilityMonthlyReportUpdateCommand, FacilityMonthlyReportViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public FacilityMonthlyReportUpdateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public FacilityMonthlyReportViewModel Execute(FacilityMonthlyReportUpdateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<FacilityMonthlyReportViewModel> ExecuteAsync(FacilityMonthlyReportUpdateCommand request)
        {
            request.Data.IsConcurrentEditing = false;
            Model.Entities.FacilityMonthlyReport entity = await unitOfWork.FacilityMonthlyReportRepository.GetByIdAsync(request.Data.Id);

            // TODO: Enable this code after production
            // TODO: Do not delete code
            //var oldNumberOfTestingUnplannedForAYear = GetValue(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberoftestingsunplannedforayear, entity);
            //var oldNumberOfTestingUnplannedFromPreviousYear = GetValue(Constant.Performance.Migration_SeedData.PerformanceIndicators.Numberoftestingunplannedfrompreviousyear, entity);


            #region Update facility report informaton

            var locationId = entity.LocationId;
            var locationInfo = await unitOfWork.MDLocationRepository.GetQuery().Where(t => t.Id == request.Data.LocationId).Select(t => new
            {
                t.IsOnShore,
                t.Name
            }).FirstOrDefaultAsync();

            if (locationInfo == null) return null;

            entity.IsOnshore = locationInfo.IsOnShore.HasValue ? locationInfo.IsOnShore.Value : false;
            entity.Remark = request.Data.ReportSectionViewModel.Where(a => a.Name.Equals(Constant.Performance.Migration_SeedData.FacilityMonthlySubSectionTemplate.Others.Name)).Select(b => b.Remark).FirstOrDefault();

            entity.PsmRemark = request.Data.ReportSectionViewModel.Where(c => c.Name.Equals(Constant.Performance.Migration_SeedData.FacilityMonthlySubSectionTemplate.PSMOthers.Name)).Select(d => d.PsmRemark).FirstOrDefault();

            //entity.IsLockedOut = false;
            //entity.EditingUserId = null;
            // Action by User
            var currentUserId = _signInManager.CurrentUserId;
            switch (request.Data.ReportAction)
            {
                case PerformanceReportAction.Submit:
                    entity.SubmitedBy = currentUserId;
                    break;
                case PerformanceReportAction.Revert:
                    entity.RevertedBy = currentUserId;
                    break;
                case PerformanceReportAction.Verify:
                    entity.VerifiedBy = currentUserId;
                    break;
            }

            // Update Report Information
            unitOfWork.FacilityMonthlyReportRepository.Update(entity);

            // Update FacilityReportData
            if (request.Data.ReportSectionViewModel.Any())
            {
                var listFacilityReportDatas = request.Data.ReportSectionViewModel
                    .SelectMany(d => d.ReportSubSectionViewModels)
                    .SelectMany(d => d.ReportDataViewModels).ToList();

                var listDirtyDatas = listFacilityReportDatas.Where(t => t.IsDirty).ToList();

                var lstReportDataIds = listDirtyDatas.Select(t => t.Id);

                var lstFacilityReportDataDatabase = await unitOfWork.FacilityMonthlyReportDataRepository
                    .GetQuery().Where(t => lstReportDataIds.Contains(t.Id)).ToListAsync();

                if (listDirtyDatas.Any())
                {
                    foreach (var reportData in listDirtyDatas)
                    {
                        var data = lstFacilityReportDataDatabase.FirstOrDefault(t => t.Id == reportData.Id);
                        if (data != null)
                        {
                            //Check Concurrency edit data by UpdateAt
                            if (!request.Data.IsSaveOverride && data.UpdatedAt != reportData.UpdatedAt)
                            {
                                request.Data.IsConcurrentEditing = true;
                                return request.Data;
                            }

                            data.IsNotAvailable = reportData.IsNotAvailable;
                            data.FacilityMonthlyReportId = entity.Id;
                            data.Value = reportData.Value;
                            data.SystemValue = reportData.SystemValue;
                            data.PIRemark = reportData.PIRemark;
                            if (string.IsNullOrWhiteSpace(data.DisplayInQuarterlyReport))
                            {
                                data.DisplayInQuarterlyReport = PerformanceHelper.GetQuarter(locationId);
                            }
                            else if (data.DisplayInQuarterlyReport.Split(new string[] { " - " },
                                         StringSplitOptions.RemoveEmptyEntries).Count() == 3)
                            {
                                data.DisplayInQuarterlyReport =
                                    data.DisplayInQuarterlyReport + string.Format(" - {0}", request.Data.Id);
                            }

                            if (request.Data.ReportAction.Equals(PerformanceReportAction.Submit))
                            {
                                data.IsReadyForReview = reportData.IsReadyForReview;

                                if (data.IsReadyForReview != null && (bool)data.IsReadyForReview)
                                {
                                    data.IsReverted = false;
                                }
                            }
                            else if (request.Data.ReportAction.Equals(PerformanceReportAction.Revert))
                            {
                                data.IsReverted = reportData.IsReverted;

                                if (reportData.IsReverted != null)
                                {
                                    data.IsReadyForReview = !reportData.IsReverted;
                                }
                            }
                            else if (request.Data.ReportAction.Equals(PerformanceReportAction.SaveAsDraft) ||
                                     request.Data.ReportAction.Equals(PerformanceReportAction.Save))
                            {
                                data.IsReadyForReview = reportData.IsReadyForReview;
                                data.IsReverted = reportData.IsReverted;
                            }

                            data.ReferenceNo = entity.ReportNo;
                            //data.SubReferenceNo = data.FacilityMonthlyReportSubSection.Name;

                            PerformanceHelper.UpdateSystemValueOfPIData(data, listFacilityReportDatas);

                            //unitOfWork.FacilityMonthlyReportDataRepository.Update(data); // Remove for EF auto trigger update
                        }
                    }
                }


                await RecalculateSpecialField(request.Data.Id, listFacilityReportDatas);
            }


            //Trigger workflow
            var wfBase = new WorkflowConfigurationBase(_componentContext);

            var wflParam = new WorkflowExecutionParam()
            {
                RecordId = request.Data.Id,
                ReferenceNo = request.Data.ReportNo,
                CommandId = request.Data.CommandId,
                UpdatingData = entity
            };

            if (request.Data.ReportAction == PerformanceReportAction.Revert)
                wflParam.UserRemark = request.Data.Remark;

            await wfBase.Execute(wflParam);

            unitOfWork.BulkSaveChanges(); // Need HA test again this bussiness
            //await unitOfWork.SaveChangesAsync();

            request.Data.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsFacilityReport(_componentContext, unitOfWork, entity);
            #endregion

            return request.Data;
        }


        private async Task RecalculateSpecialField(Guid reportId, List<FacilityMonthlyReportDataViewModel> listFacilityReportDatas)
        {
            var fieldNeedToRecalculateQuery = unitOfWork.FacilityMonthlyReportDataRepository.GetQuery()
                .Where(d => d.FacilityMonthlyReportId == reportId).Where(d =>
                    d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators
                        .TotalRecordableCaseFrequencyTRCF.InternalName ||
                    d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators
                        .LostTimeInjuryFrequencyLTIF.InternalName ||
                    d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.FatalAccidentRate
                        .InternalName ||
                    d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators
                        .TotalRecordableOccupationalIllnessFrequency.InternalName);

            var fieldNeedToRecalculate = await fieldNeedToRecalculateQuery.ToListAsync();

            if (fieldNeedToRecalculate.Any())
            {
                var totalManhours = listFacilityReportDatas.Where(d => d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal).Select(d => d).FirstOrDefault();
                if (totalManhours != null)
                {
                    var isUnableToCalculate = (totalManhours.IsNotAvailable.HasValue && totalManhours.IsNotAvailable.Value) || totalManhours.SystemValue == 0;

                    foreach (var field in fieldNeedToRecalculate)
                    {
                        field.IsNotAvailable = isUnableToCalculate;
                        //unitOfWork.FacilityMonthlyReportDataRepository.Update(field);
                    }
                }
            }
        }
    }
}
