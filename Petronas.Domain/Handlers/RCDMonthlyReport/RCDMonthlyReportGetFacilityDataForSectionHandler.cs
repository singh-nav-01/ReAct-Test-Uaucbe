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
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class RCDMonthlyReportGetFacilityDataForSectionHandler : BaseHandler, ICommandHandler<RCDMonthlyReportGetFacilityDataForSectionCommand, List<RCDSectionFacilityDataViewModel>>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        private Dictionary<string, decimal> _integrationData;
        private decimal? _totalManHourWorked;
        private bool? _isTotalManHourNotAvail;
        public RCDMonthlyReportGetFacilityDataForSectionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public List<RCDSectionFacilityDataViewModel> Execute(RCDMonthlyReportGetFacilityDataForSectionCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<List<RCDSectionFacilityDataViewModel>> ExecuteAsync(RCDMonthlyReportGetFacilityDataForSectionCommand command)
        {
            var lisFacilityReport = new List<RCDSectionFacilityDataViewModel>();

            var listAllFacilityReport = unitOfWork.FacilityMonthlyReportRepository.GetQuery().Where(d => d.MDEnterpriseId == command.EnterpriseId && d.ReportingPeriodYear == command.Year && d.Status == Constant.Performance.PerformanceReportStatus.Reviewed && d.ReportingPeriodMonth == command.Month);

            var allLocationInfos = await unitOfWork.MDLocationRepository.GetQuery().Where(t => t.MDEnterpriseId == command.EnterpriseId)
                .Select(t => new
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsOnshore = t.IsOnShore.HasValue && t.IsOnShore.Value
                }).ToDictionaryAsync(t => t.Id);

            foreach (var facilityReport in listAllFacilityReport)
            {
                if (allLocationInfos.ContainsKey(facilityReport.LocationId))
                {
                    if (facilityReport.FacilityMonthlyReportSection != null)
                    {
                        var facilityMonthlyReportSection = facilityReport.FacilityMonthlyReportSection.Where(f => !f.IsDeleted && f.Name == command.SectionName);

                        if (facilityMonthlyReportSection.Any())
                        {
                            foreach (var section in facilityMonthlyReportSection)
                            {
                                // Get ReportSubSection Info
                                if (section.FacilityMonthlyReportSubSection != null)
                                {
                                    var facilityMonthlyReportSubSection = section.FacilityMonthlyReportSubSection.Where(f => !f.IsDeleted).OrderBy(f => f.SequenceNo);

                                    foreach (var subSection in facilityMonthlyReportSubSection)
                                    {
                                        RCDSectionFacilityDataViewModel facilityMonthlyReportSubSectionItem =
                                            new RCDSectionFacilityDataViewModel
                                            {
                                                Id = subSection.Id,
                                                FacilityMonthlyReportSectionId = subSection.FacilityMonthlyReportSectionId,
                                                Name = subSection.Name,
                                                SequenceNo = subSection.SequenceNo,
                                                LocationName = allLocationInfos[facilityReport.LocationId].Name,
                                                IsOnshore = allLocationInfos[facilityReport.LocationId].IsOnshore,
                                                LocationId = facilityReport.LocationId,
                                                SectionName = section.Name
                                            };

                                        // Get ReportData
                                        var facilityMonthlyReportData = subSection.FacilityMonthlyReportData.OrderBy(f => f.SequenceNo).ThenBy(f => f.DisplayName);
                                        var facilityMonthlyReportDataItemsTemp = new List<FacilityMonthlyReportDataViewModel>();

                                        foreach (var data in facilityMonthlyReportData)
                                        {
                                            bool isNotAvail = false;
                                            var facilityMonthlyReportDateItemObj = new FacilityMonthlyReportDataViewModel
                                            {
                                                Id = data.Id,
                                                FacilityMonthlyReportSubSectionId = data.FacilityMonthlyReportSubSectionId,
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
                                                SystemValue = data.SystemValue,
                                                SystemValueWebService = data.SystemValueWebService,
                                                HasAvailableTooltip = data.HasAvailableTooltip,
                                                Tooltip = data.Tooltip,
                                                OtherTooltip = data.OtherTooltip,
                                                IsNotAvailable = isNotAvail ? true : data.IsNotAvailable,
                                                IsDeleted = data.IsDeleted,
                                                PIRemark = data.PIRemark,
                                                DisplayValue = data.Value.HasValue ? PerformanceHelper.DisplayValue(data.DataType, data.IsNotAvailable,
                                                                                          data.Value, data.InternalName)
                                                                                          : PerformanceHelper.DisplayValue(data.DataType, data.IsNotAvailable,
                                                                                          data.SystemValue, data.InternalName)
                                            };
                                            facilityMonthlyReportDataItemsTemp.Add(facilityMonthlyReportDateItemObj);
                                        }
                                        facilityMonthlyReportSubSectionItem.FacilityMonthlyReportDataViewModels = facilityMonthlyReportDataItemsTemp;

                                        lisFacilityReport.Add(facilityMonthlyReportSubSectionItem);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return lisFacilityReport;
        }
    }
}
