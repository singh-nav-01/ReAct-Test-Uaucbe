using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Petronas.Domain.ViewModel.RCDMonthlyReport;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class RCDMonthlyReportReadHandler : BaseHandler, ICommandHandler<RCDMonthlyReportReadCommand, RCDMonthlyReportViewModel>
    {
        private readonly IComponentContext _componentContext;
        public RCDMonthlyReportReadHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
        }

        public RCDMonthlyReportViewModel Execute(RCDMonthlyReportReadCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RCDMonthlyReportViewModel> ExecuteAsync(RCDMonthlyReportReadCommand command)
        {
            // Get Data for ReportTempate
            var item = await unitOfWork.RCDMonthlyReportRepository.GetByIdAsync(command.Id);
            //item.Remark = await GetAllRemark(item.MDEnterpriseId, item.ReportingPeriodMonth);

            //if (item != null && performanceHelper.HavePermission(item.LocationId))
            if (item != null)
            {
                // Report  Info
                var locationInfo = await unitOfWork.MDLocationRepository.GetQuery()
                    .Where(t => t.Id == item.LocationId)
                    .Select(t => new
                    {
                        Name = t.Name,
                        IsOnShore = t.IsOnShore.HasValue && t.IsOnShore.Value
                    }).FirstOrDefaultAsync();

                var result = new RCDMonthlyReportViewModel
                {
                    Id = item.Id,
                    ReportNo = item.ReportNo,
                    iHSEReferenceMonthlyNo = item.iHSEReferenceMonthlyNo,
                    iHSEReferenceQuarterlyNo = item.iHSEReferenceQuarterlyNo,
                    LocationId = item.LocationId,
                    LocationName = locationInfo != null ? locationInfo.Name : string.Empty,
                    LocationType = locationInfo != null && locationInfo.IsOnShore ? Constant.Performance.LocationTypeOfShore.OnShore : Constant.Performance.LocationTypeOfShore.OffShore,
                    ReportingPeriodMonth = item.ReportingPeriodMonth,
                    ReportingPeriodYear = item.ReportingPeriodYear,
                    Status = item.Status,
                    CreatedBy = string.Format("{0} ({1})", ((item.InsertedBy != null) ? item.InsertedBy.DisplayName : "System"), item.InsertedAt.ToString("dd MMM yyyy")),
                    ApprovedBy = item.ApprovedBy ?? "-",
                    InsertedAt = item.InsertedAt,
                    UpdatedBy = item.UpdatedBy.DisplayName,
                    UpdatedAt = item.UpdatedAt,
                    Remark = item.Remark,
                    PSMRemark = item.PsmRemark,
                    MDEnterpriseId = item.MDEnterpriseId
                };

                var countReadyData = 0;
                var countSubsection = 0;

                if (item.RCDMonthlyReportSection != null)
                {
                    var rcdMonthlyReportSection = item.RCDMonthlyReportSection.Where(f => !f.IsDeleted).OrderBy(f => f.SequenceNo).ToList();

                    if (rcdMonthlyReportSection.Any())
                    {
                        // Get ReportSection Info
                        var rcdMonthlyReportSectionViewModels = new List<RCDMonthlyReportSectionViewModel>();
                        foreach (var section in rcdMonthlyReportSection)
                        {
                            RCDMonthlyReportSectionViewModel rcdMonthlyReportSectionItem = new RCDMonthlyReportSectionViewModel
                            {
                                Id = section.Id,
                                RCDMonthlyReportId = section.RCDMonthlyReportId,
                                Name = section.Name,
                                Description = section.Description,
                                SequenceNo = section.SequenceNo,
                                Remark = item.Remark,
                                PsmRemark = item.PsmRemark
                            };

                            // Get ReportSubSection Info
                            if (section.RCDMonthlyReportSubSection != null)
                            {
                                var rcdMonthlyReportSubSections = section.RCDMonthlyReportSubSection.Where(f => !f.IsDeleted).OrderBy(f => f.SequenceNo).ToList();
                                var rcdMonthlyReportSubSectionItemsTemp = new List<RCDMonthlyReportSubSectionViewModel>();

                                countSubsection += rcdMonthlyReportSubSections.Count();
                                foreach (var subSection in rcdMonthlyReportSubSections)
                                {
                                    var rcdMonthlyReportSubSectionItem = new RCDMonthlyReportSubSectionViewModel
                                    {
                                        Id = subSection.Id,
                                        RCDMonthlyReportSectionId = subSection.RCDMonthlyReportSectionId,
                                        Name = subSection.Name,
                                        Description = subSection.Description,
                                        SequenceNo = subSection.SequenceNo,
                                        IsManHours = subSection.IsManHours,
                                        HasCompanyAndContractorHeader = PerformanceHelper.SubSectionHasCompanyAndContractorHeader.Any(t => t == subSection.Name)
                                    };

                                    var rcdMonthlyReportDatas = subSection.RCDMonthlyReportData.OrderBy(f => f.SequenceNo).ThenBy(f => f.DisplayName).ToList();
                                    var rcdMonthlyReportDataItemsTemp = new List<RCDMonthlyReportDataViewModel>();

                                    foreach (var data in rcdMonthlyReportDatas)
                                    {
                                        var rcdMonthlyReportDataItem = new RCDMonthlyReportDataViewModel
                                        {
                                            Id = data.Id,
                                            RCDMonthlyReportSubSectionId = data.RCDMonthlyReportSubSectionId,
                                            InternalName = data.InternalName,
                                            DisplayName = data.DisplayName.Replace(Constant.Performance.FieldType.Company, ""),
                                            SequenceNo = data.SequenceNo,
                                            DataType = data.DataType,
                                            MaxLength = data.MaxLength,
                                            IsRequired = data.IsRequired,
                                            OffshoreValue = data.OffshoreValue,
                                            OnshoreValue = data.OnshoreValue,
                                            OffshoreSystemValue = data.OffshoreSystemValue,
                                            OnshoreSystemValue = data.OnshoreSystemValue,
                                            IsReadyForReview = data.IsReadyForReview,
                                            IsReadyForApprove = data.IsReadyForApprove,
                                            IsReverted = data.IsReverted,
                                            HasCompany = data.HasCompany,
                                            HasContractor = data.HasContractor,
                                            HasTotal = data.HasTotal,
                                            HasSystemValue = data.HasSystemValue,
                                            SystemValueWebService = data.SystemValueWebService,
                                            HasAvailableTooltip = data.HasAvailableTooltip,
                                            HasDisplaySameRow = data.HasDisplaySameRow,

                                            Tooltip = data.Tooltip,
                                            OtherTooltip = data.OtherTooltip,
                                            IsDeleted = data.IsDeleted,
                                            DisplayConsolidateOffshoreValue = PerformanceHelper.DisplayConsolidateValue(data.HasSystemValue, data.DataType, data.OffshoreSystemValue, data.OffshoreValue, data.InternalName),
                                            DisplayConsolidateOnshoreValue = PerformanceHelper.DisplayConsolidateValue(data.HasSystemValue, data.DataType, data.OnshoreSystemValue, data.OnshoreValue, data.InternalName),
                                            SystemValue = data.SystemValue,
                                            Value = data.Value,
                                            IsNotAvailable = data.IsNotAvailable,
                                            PIRemark = data.PIRemark,
                                            UpdatedAt = data.UpdatedAt,
                                        };
                                        rcdMonthlyReportDataItemsTemp.Add(rcdMonthlyReportDataItem);
                                    }
                                    rcdMonthlyReportSubSectionItem.ReportDataViewModels = rcdMonthlyReportDataItemsTemp;

                                    if (rcdMonthlyReportDatas.Where(m => !m.IsDeleted).All(m => m.IsReadyForApprove == true))
                                    {
                                        countReadyData++;
                                    }

                                    rcdMonthlyReportSubSectionItemsTemp.Add(rcdMonthlyReportSubSectionItem);
                                }
                                rcdMonthlyReportSectionItem.ReportSubSectionViewModels = rcdMonthlyReportSubSectionItemsTemp;
                            }
                            rcdMonthlyReportSectionViewModels.Add(rcdMonthlyReportSectionItem);
                        }
                        result.ReportSectionViewModels = rcdMonthlyReportSectionViewModels;
                    }
                }
                result.CountReadyData = countReadyData;
                result.CountSubsection = countSubsection;

                bool isRcdWithoutFacility = await unitOfWork.WorkflowInstanceRepository.GetQuery()
                                                            .Where(t => t.RecordId == command.Id)
                                                            .AnyAsync(t => t.WorkflowState.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility);

                if (isRcdWithoutFacility)
                {
                    // TODO: Get data from integration
                    // 
                    //
                    result.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, item.Id, item, WorkflowConfigurationConstant.WorkflowName.OPUReportWithoutFacility);
                    result.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsRCDReport(_componentContext, item,
                        WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility,
                        WorkflowConfigurationConstant.WorkflowName.PSMTabOPUReportWithoutFacility);

                    var hserevert = await unitOfWork.WorkflowHistoryRepository.GetQuery().OrderByDescending(c => c.InsertedAt)
                   .FirstOrDefaultAsync(c => c.WorkflowName == WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility
                   && c.RecordId == result.Id
                   && c.ToState == Constant.Performance.PerformanceReportStatus.Reverted);
                    result.HSERemarkForRevert = hserevert != null ? hserevert.Remark : string.Empty;

                    var psmrevert = await unitOfWork.WorkflowHistoryRepository
                        .GetQuery().OrderByDescending(c => c.InsertedAt)
                        .FirstOrDefaultAsync(c => c.WorkflowName == WorkflowConfigurationConstant.WorkflowName.PSMTabOPUReportWithoutFacility
                        && c.RecordId == result.Id
                        && c.ToState == Constant.Performance.PerformanceReportStatus.Reverted);
                    result.PSMRemarkForRevert = psmrevert != null ? psmrevert.Remark : string.Empty;

                    return result;
                }
                else
                {
                    result.Workflow = await PerformanceHelper.GetWorkflow(_componentContext, item.Id, item, WorkflowConfigurationConstant.WorkflowName.RCDReport);
                    result.SubWorkflowViewModels = await PerformanceHelper.GetAllSubworkflowsRCDReport(_componentContext, item,
                        WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport,
                        WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport);

                    var hserevert = await unitOfWork.WorkflowHistoryRepository
                       .GetQuery().OrderByDescending(c => c.InsertedAt)
                       .FirstOrDefaultAsync(c => c.WorkflowName == WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport
                       && c.RecordId == result.Id
                       && c.ToState == Constant.Performance.PerformanceReportStatus.Reverted);
                    result.PSMRemarkForRevert = hserevert != null ? hserevert.Remark : string.Empty;

                    var psmrevert = await unitOfWork.WorkflowHistoryRepository.GetQuery().OrderByDescending(c => c.InsertedAt)
                        .FirstOrDefaultAsync(c => c.WorkflowName == WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport
                        && c.RecordId == result.Id
                        && c.ToState == Constant.Performance.PerformanceReportStatus.Reverted);
                    result.PSMRemarkForRevert = psmrevert != null ? psmrevert.Remark : string.Empty;
                }

                return result;
            }

            return null;
        }

        private async Task<string> GetAllRemark(Guid? enterpriseId, int reportingMonth)
        {
            string remark = "<label>";
            var listRemark = await unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(d =>
                d.ReportingPeriodMonth == reportingMonth
                && !string.IsNullOrEmpty(d.Remark)
                && d.Status == Constant.Performance.PerformanceReportStatus.Reviewed
            ).Select(t => new
            {
                t.LocationId,
                t.Remark
            }).ToListAsync();

            if (listRemark.Any())
            {
                var enterpriseName = enterpriseId.HasValue ? await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(t => t.Id == enterpriseId).Select(t => t.Name).FirstOrDefaultAsync() : string.Empty;

                var lstComment = listRemark.Select(d => new
                {
                    LocationName =
                         string.Format("<b style='color:#00a59d'>{0}:</b><br/>", enterpriseName),
                    Remark = HttpUtility.HtmlEncode(d.Remark.Replace("\n", "<br/>"))
                }).OrderBy(d => d.LocationName);
                remark += string.Join("<br/>", lstComment.Select(d => new
                {
                    Comment = string.Format("{0}{1}<br/>", d.LocationName, d.Remark)
                }).Select(d => d.Comment));
            }
            remark += "</label>";
            return remark;
        }

    }
}
