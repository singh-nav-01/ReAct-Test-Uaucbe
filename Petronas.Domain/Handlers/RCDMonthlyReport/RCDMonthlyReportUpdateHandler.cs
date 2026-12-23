using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.RCDMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;
using Petronas.Domain.ViewModel.RCDMonthlyReport;
using Petronas.Workflow.Core.Base;
using Petronas.Workflow.Core.Model;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class RCDMonthlyReportUpdateHandler : BaseHandler, ICommandHandler<RCDMonthlyReportUpdateCommand, RCDMonthlyReportViewModel>
    {
        private readonly IComponentContext _componentContext;

        public RCDMonthlyReportUpdateHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
        }

        public RCDMonthlyReportViewModel Execute(RCDMonthlyReportUpdateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RCDMonthlyReportViewModel> ExecuteAsync(RCDMonthlyReportUpdateCommand request)
        {
            if (request.Data.Id != Guid.Empty)
            {
                bool isRcdWithoutFacility = await unitOfWork.WorkflowInstanceRepository.GetQuery()
                    .Where(t => t.RecordId == request.Data.Id)
                    .AnyAsync(t => t.WorkflowState.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility);

                var entity = await unitOfWork.RCDMonthlyReportRepository.GetByIdAsync(request.Data.Id);

                entity.Remark = request.Data.ReportSectionViewModels.Where(a => a.Name.Equals(Constant.Performance.Migration_SeedData.FacilityMonthlySubSectionTemplate.Others.Name)).Select(b => b.Remark).FirstOrDefault();

                entity.PsmRemark = request.Data.ReportSectionViewModels.Where(c => c.Name.Equals(Constant.Performance.Migration_SeedData.FacilityMonthlySubSectionTemplate.PSMOthers.Name)).Select(d => d.PsmRemark).FirstOrDefault();

                unitOfWork.RCDMonthlyReportRepository.Update(entity);

                if (isRcdWithoutFacility)
                    await UpdateReportWithoutFacility(request, entity);
                else
                    await UpdateReportWithFacility(request, entity);

                request.Data.Status = entity.Status;
                request.Data.MDEnterpriseId = entity.MDEnterpriseId;
                return request.Data;
            }

            return null;
        }

        private async Task UpdateReportWithoutFacility(RCDMonthlyReportUpdateCommand request, Model.Entities.RCDMonthlyReport entity)
        {
            var allRcdDatas = request.Data.ReportSectionViewModels
                                    .SelectMany(d => d.ReportSubSectionViewModels)
                                    .SelectMany(d => d.ReportDataViewModels).ToList();

            var referenceDatas = allRcdDatas.Cast<FacilityMonthlyReportDataViewModel>().ToList();

            var dirtyPiDatas = allRcdDatas.Where(t => t.IsDirty).ToList();

            var lstReportDataIds = dirtyPiDatas.Select(t => t.Id);

            var lstRcdReportDataDatabase = await unitOfWork.RCDMonthlyReportDataRepository
                .GetQuery()
                .Where(t => lstReportDataIds.Contains(t.Id))
                .ToListAsync();

            //Temporary set onshore offshore data
            bool isOnshoreData = entity.Location.IsOnShore.HasValue && entity.Location.IsOnShore.Value;

            if (dirtyPiDatas.Any())
            {
                foreach (var reportData in dirtyPiDatas)
                {
                    var data = lstRcdReportDataDatabase.FirstOrDefault(t => t.Id == reportData.Id);
                    if (data != null)
                    {
                        //Check Concurrency edit data by UpdateAt
                        if (!request.Data.IsSaveOverride && data.UpdatedAt != reportData.UpdatedAt)
                        {
                            request.Data.IsConcurrentEditing = true;
                            return;
                        }

                        data.IsNotAvailable = reportData.IsNotAvailable;
                        data.Value = reportData.Value;
                        data.SystemValue = reportData.SystemValue;
                        data.PIRemark = reportData.PIRemark;

                        PerformanceHelper.UpdateSystemValueOfPIData(data, referenceDatas);
                        //TODO: Check with Helmi later 
                        //Because currently BU report need to consolidate data from onshore and offshore
                        if (isOnshoreData)
                        {
                            if (data.HasSystemValue.HasValue && data.HasSystemValue.Value)
                            {
                                data.OnshoreSystemValue = data.SystemValue;
                            }
                            else
                            {
                                data.OnshoreValue = data.Value;
                            }
                        }
                        else
                        {
                            if (data.HasSystemValue.HasValue && data.HasSystemValue.Value)
                            {
                                data.OffshoreSystemValue = data.SystemValue;
                            }
                            else
                            {
                                data.OffshoreValue = data.Value;
                            }
                        }
                    }
                }
            }

            await RecalculateSpecialField(request.Data.Id, allRcdDatas);

            // Trigger workflow
            var wfBase = new WorkflowConfigurationBase(_componentContext);
            var wflParam = new WorkflowExecutionParam()
            {
                RecordId = request.Data.Id,
                ReferenceNo = request.Data.ReportNo,
                CommandId = request.Data.CommandId,
                UpdatingData = entity
            };
            if (request.Data.ReportAction == PerformanceReportAction.Revert)
            {
                wflParam.UserRemark = request.Data.Remark;
            }
            await wfBase.Execute(wflParam);

            await unitOfWork.SaveChangesAsync();

            request.Data.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, entity.Id, entity, WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility);
            request.Data.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsRCDReport(_componentContext, entity,
                WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility, WorkflowConfigurationConstant.WorkflowName.PSMTabOPUReportWithoutFacility);
        }

        private async Task RecalculateSpecialField(Guid reportId, List<ViewModel.RCDMonthlyReportDataViewModel> listReportDatas)
        {
            var fieldNeedToRecalculateQuery = unitOfWork.RCDMonthlyReportDataRepository.GetQuery()
                .Where(d => d.RCDMonthlyReportId == reportId).Where(d =>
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
                var totalManhours = listReportDatas.Where(d => d.InternalName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal).Select(d => d).FirstOrDefault();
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

        private async Task UpdateReportWithFacility(RCDMonthlyReportUpdateCommand request, Model.Entities.RCDMonthlyReport entity)
        {
            if (request.Data.ReportSectionViewModels != null && request.Data.ReportSectionViewModels.Any())
            {
                var rcdMonthlyReportDataItems = request.Data.ReportSectionViewModels.SelectMany(d => d.ReportSubSectionViewModels).SelectMany(d => d.ReportDataViewModels).ToDictionary(d => d.Id, d => d.IsReadyForApprove);
                var rcdMonthlyReportDatas = entity.RCDMonthlyReportSection.SelectMany(d => d.RCDMonthlyReportSubSection).SelectMany(d => d.RCDMonthlyReportData);
                if (rcdMonthlyReportDataItems.Any())
                {
                    foreach (var data in rcdMonthlyReportDatas.Where(data => rcdMonthlyReportDataItems.ContainsKey(data.Id)))
                    {
                        data.IsReadyForApprove = rcdMonthlyReportDataItems[data.Id];
                        data.IsReverted = !rcdMonthlyReportDataItems[data.Id];
                        data.RCDMonthlyReportId = entity.Id;

                        unitOfWork.RCDMonthlyReportDataRepository.Update(data);
                    }
                }
            }

            // Trigger workflow
            var wfBase = new WorkflowConfigurationBase(_componentContext);
            var wflParam = new WorkflowExecutionParam()
            {
                RecordId = request.Data.Id,
                ReferenceNo = request.Data.ReportNo,
                CommandId = request.Data.CommandId,
                UpdatingData = entity
            };
            if (request.Data.ReportAction == PerformanceReportAction.Revert)
            {
                wflParam.UserRemark = request.Data.Remark;
            }
            await wfBase.Execute(wflParam);

            await unitOfWork.SaveChangesAsync();

            request.Data.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, entity.Id, entity, WorkflowConfigurationConstant.WorkflowName.RCDReport);
            request.Data.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsRCDReport(_componentContext, entity,
                WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport, WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport);
        }
    }
}