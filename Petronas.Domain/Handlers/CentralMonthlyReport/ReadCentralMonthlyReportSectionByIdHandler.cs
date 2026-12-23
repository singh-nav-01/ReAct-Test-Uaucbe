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
using Petronas.Domain.ViewModel.CentralMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using static Petronas.Core.Common.Constant.Performance;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class ReadCentralMonthlyReportSectionByIdHandler : BaseHandler, ICommandHandler<ReadCentralMonthlyReportSectionByIdCommand, CentralMonthlyReportSectionViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;


        public ReadCentralMonthlyReportSectionByIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public CentralMonthlyReportSectionViewModel Execute(ReadCentralMonthlyReportSectionByIdCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<CentralMonthlyReportSectionViewModel> ExecuteAsync(ReadCentralMonthlyReportSectionByIdCommand command)
        {
            var result = await unitOfWork.CentralMonthlyReportSectionRepository.GetQuery()
                        .Select(item => new CentralMonthlyReportSectionViewModel
                        {
                            Id = item.Id,
                            MdEnterpriseId = item.CentralMonthlyReport.MDEnterpriseId,
                            CentralMonthlyReportId = item.CentralMonthlyReportId,
                            Description = item.Description,
                            Name = item.Name,
                            SequenceNo = item.SequenceNo,
                            ReportingPeriodMonth = item.CentralMonthlyReport.ReportingPeriodMonth,
                            ReportingPeriodYear = item.CentralMonthlyReport.ReportingPeriodYear,
                            CentralMonthlyReportSubSectionListViewModel =
                                item.CentralMonthlyReportSubSection.Select(
                                    o => new CentralMonthlyReportSubSectionViewModel
                                    {
                                        Id = o.Id,
                                        Name = o.Name,
                                        Description = o.Description,
                                        SequenceNo = o.SequenceNo,
                                        IsManHours = o.IsManHours,
                                        CentralMonthlyReportSectionId = o.CentralMonthlyReportSectionId,
                                        CentralMonthlyReportDataListViewModel =
                                            o.CentralMonthlyReportData.Select(
                                                data => new CentralMonthlyReportDataViewModel
                                                {
                                                    Id = data.Id,
                                                    CentralMonthlyReportSubSectionId =
                                                        data.CentralMonthlyReportSubSectionId,
                                                    DataType = data.DataType,
                                                    SequenceNo = data.SequenceNo,
                                                    FieldName = data.FieldName,
                                                    MdEnterpriseId = item.CentralMonthlyReport.MDEnterpriseId,
                                                    DisplayName = data.DisplayName,
                                                    HasAvailableTooltip = data.HasAvailableTooltip,
                                                    HasDisplaySameRow = data.HasDisplaySameRow,
                                                    Tooltip = data.Tooltip,
                                                    OtherTooltip = data.OtherTooltip,
                                                    OnshoreValue = data.OnshoreValue,
                                                    OffshoreValue = data.OffshoreValue,
                                                }).OrderBy(data => data.SequenceNo)
                                    }).OrderBy(o => o.SequenceNo),
                            InsertedBy = item.InsertedBy.DisplayName,
                            InsertedAt = item.InsertedAt,
                            UpdatedBy = item.UpdatedBy.DisplayName,
                            UpdatedAt = item.UpdatedAt,
                        }).FirstOrDefaultAsync(item => item.Id == command.Id);

            result.CentralMonthlyReportSubSectionListViewModel = result.CentralMonthlyReportSubSectionListViewModel.ToList();
            result.RCDSections = await GetRCDMonthlyReportSections(result);

            // Get OnshoreDisplayValue - OffshoreDisplayValue
            foreach (var subSection in result.CentralMonthlyReportSubSectionListViewModel)
            {
                if (subSection.Name == Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.Manhours.Name)
                {
                    var totalManhourWorked = subSection.CentralMonthlyReportDataListViewModel.FirstOrDefault(x =>
                                             x.FieldName == Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal);

                    if (totalManhourWorked != null)
                    {
                        subSection.TotalManhourWorkedDisplayName = totalManhourWorked.DisplayName;
                        subSection.TotalManhourWorkedOnShoreValue = GetDisplayValue(totalManhourWorked.OnshoreValue, totalManhourWorked.FieldName, totalManhourWorked.DataType);
                        subSection.TotalManhourWorkedOffShoreValue = GetDisplayValue(totalManhourWorked.OffshoreValue, totalManhourWorked.FieldName, totalManhourWorked.DataType);
                    }

                    //Get 2 item: Total Man-Hours Company - Total Man-Hours Contractor
                    subSection.CentralMonthlyReportDataListViewModel = subSection.CentralMonthlyReportDataListViewModel.Where(t => t.FieldName != Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.InternalName && t.FieldName != Constant.Performance.Migration_SeedData.PerformanceIndicators.TotalManhoursFor.TotalManhoursForTotal).ToList();

                    if (subSection.CentralMonthlyReportDataListViewModel.Count() == 2)
                    {
                        subSection.CentralMonthlyReportDataListViewModel =
                            subSection.CentralMonthlyReportDataListViewModel.OrderByDescending(x => x.HasDisplaySameRow.HasValue);

                        var firstItem = subSection.CentralMonthlyReportDataListViewModel.ToArray()[0];
                        var secondeItem = subSection.CentralMonthlyReportDataListViewModel.ToArray()[1];

                        if ((firstItem.HasDisplaySameRow.HasValue && firstItem.HasDisplaySameRow.Value) || (secondeItem.HasDisplaySameRow.HasValue && secondeItem.HasDisplaySameRow.Value))
                        {

                            //Merge 2 item to only 1 item to display
                            var newManHourseData = new List<CentralMonthlyReportDataViewModel>
                            {
                                new CentralMonthlyReportDataViewModel
                                      {
                                          DisplayName = "Total Man-Hours",
                                          HasAvailableTooltip = true,
                                          CentralMonthlyReportSubSectionId = subSection.Id,
                                          FieldName = "Total Man-Hours",
                                          MdEnterpriseId = result.MdEnterpriseId,
                                          Tooltip = "Number of hours worked by all staffs and contractors.",
                                          DataType = secondeItem.DataType,
                                          OnshoreValue = firstItem.OnshoreValue,
                                          OffshoreValue = firstItem.OffshoreValue,
                                          OnshoreContractorValue = GetDisplayValue(secondeItem.OnshoreValue, secondeItem.FieldName, secondeItem.DataType),
                                          OffshoreContractorValue = GetDisplayValue(secondeItem.OffshoreValue, secondeItem.FieldName, secondeItem.DataType)
                                      }
                            };
                            subSection.CentralMonthlyReportDataListViewModel = newManHourseData;
                        }
                    }
                }

                subSection.CentralMonthlyReportDataListViewModel = subSection.CentralMonthlyReportDataListViewModel.ToList();
                foreach (var reportData in subSection.CentralMonthlyReportDataListViewModel)
                {
                    if (reportData.OnshoreValue.HasValue)
                        reportData.OnshoreDisplayValue = GetDisplayValue(reportData.OnshoreValue, reportData.FieldName, reportData.DataType);

                    if (reportData.OffshoreValue.HasValue)
                        reportData.OffshoreDisplayValue = GetDisplayValue(reportData.OffshoreValue, reportData.FieldName, reportData.DataType);
                }
            }

            return result;
        }

        // get approved RCD reports of enterprise 
        public async Task<List<RCDMonthlyReportSectionViewModel>> GetRCDMonthlyReportSections(CentralMonthlyReportSectionViewModel sectionInfo)
        {
            var q = unitOfWork.RCDMonthlyReportRepository.GetQuery();
            q = q.Where(c => c.ReportingPeriodMonth == sectionInfo.ReportingPeriodMonth);
            q = q.Where(c => c.ReportingPeriodYear == sectionInfo.ReportingPeriodYear);
            q = q.Where(c => c.Status == PerformanceReportStatus.Approved);

            //Get all root location 
            var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new TreeNodeViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId
                }).ToListAsync();
            var enterprise = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, sectionInfo.MdEnterpriseId).ToList();
            q = q.Where(c => enterprise.Contains(c.MDEnterpriseId));

            var rcdSections = await q.SelectMany(item => item.RCDMonthlyReportSection).Where(x => x.Name == sectionInfo.Name).Select(item =>
             new RCDMonthlyReportSectionViewModel
             {
                 Id = item.Id,
                 //Description = item.Description,
                 RCDMonthlyReportLocation = item.RCDMonthlyReport.Location.Name,
                 SequenceNo = item.SequenceNo,
                 Name = item.Name,
                 ReportSubSectionViewModels =
                                 item.RCDMonthlyReportSubSection.Select(
                                     o => new RCDMonthlyReportSubSectionViewModel
                                     {
                                         Id = o.Id,
                                         Name = o.Name,
                                         //Description = o.Description,
                                         SequenceNo = o.SequenceNo,
                                         ReportDataViewModels =
                                             o.RCDMonthlyReportData.Select(
                                                 data => new RCDMonthlyReportDataViewModel
                                                 {
                                                     Id = data.Id,
                                                     SequenceNo = data.SequenceNo,
                                                     DisplayName = data.DisplayName,
                                                     Value = data.HasSystemValue.HasValue && data.HasSystemValue.Value ?
                                                     data.OnshoreSystemValue ?? 0 + data.OffshoreSystemValue ?? 0 : data.OnshoreValue ?? 0 + data.OffshoreValue ?? 0,
                                                 }).OrderBy(data => data.SequenceNo)
                                     }).OrderBy(o => o.SequenceNo),
             }).ToListAsync();
            return rcdSections;
        }

        //public CentralMonthlyReportSubSectionViewModel[] AddRCDSectionsIntoSubsection(CentralMonthlyReportSubSectionViewModel[] report, RCDMonthlyReportSectionViewModel[] rcdSections)
        //{
        //    foreach (CentralMonthlyReportSubSectionViewModel sub in report)
        //    {
        //        foreach (CentralMonthlyReportDataViewModel data in sub.CentralMonthlyReportDataListViewModel)
        //        {
        //            foreach (RCDMonthlyReportSectionViewModel rcdSection in rcdSections)
        //            {

        //            }
        //        }
        //    }
        //    return report;
        //}

        public string GetDisplayValue(decimal? value, string internalName = "", string dataType = Constant.Performance.FieldDataType.Int)
        {
            var isPercentageUnit = internalName.Contains("Percentage");
            if (!string.IsNullOrEmpty(dataType) && dataType.ToLower().Equals(Constant.Performance.FieldDataType.Int.ToLower()))
            {
                return value.HasValue
                    ? Decimal.ToInt32(value.Value).ToString("N0")
                    : Constant.Performance.NotAvailable;
            }
            if (dataType == Constant.Performance.FieldDataType.Percentage)
            {
                return value.HasValue
                    ? Math.Round((value.Value), 2).ToString("N2") + " %"
                    : Constant.Performance.NotAvailable;
            }
            return value.HasValue
                ? !isPercentageUnit ? Math.Round((value.Value), 3).ToString("N3") : Math.Round((value.Value), 2).ToString("N2")
                : Constant.Performance.NotAvailable;

        }
    }
}
