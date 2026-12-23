using ClosedXML.Excel;
using Petronas.Core.Common;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers
{
    public class BaseExportExcelHandler : BaseHandler
    {
        private readonly IApplicationSignInManager _signInManager;

        public BaseExportExcelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            unitOfWork.DataContext.Database.CommandTimeout = 360;
        }

        protected FileDownloadViewModel CreateExcelFile(string level, string module, DataTable filterTableResult)
        {
            var result = new FileDownloadViewModel()
            {
                FileName = $"{level}_{module}_{DateTime.Now.ToString("yyyyMMdd")}.xlsx",
                FileStream = new MemoryStream()
            };

            using (var excelWorkbook = new XLWorkbook())
            {
                // 3. Export excel from Datatable
                excelWorkbook.Worksheets.Add(filterTableResult, module);

                excelWorkbook.SaveAs(result.FileStream);
                result.FileStream.Position = 0;
            }

            return result;
        }

        protected string GetLevelName(IEnterpriseCommand request)
        {
            var result = Constant.EnterpriseName.PetronasGroup;
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    result = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.Id == request.BuId)
                        .Select(x => x.Name)
                        .FirstOrDefault();
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    request.CurrentLocation = _signInManager.CurrentLocation;
                    if (request.SubBuId != null)
                    {
                        result = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.Id == request.SubBuId)
                            .Select(x => x.Name)
                            .FirstOrDefault();
                    }
                    if (request.OpuId != null)
                    {
                        result = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.Id == request.OpuId)
                            .Select(x => x.Name)
                            .FirstOrDefault();
                    }
                    if (request.LocationId != null)
                    {
                        result = unitOfWork.MDLocationRepository.GetQuery(x => x.Id == request.LocationId)
                            .Select(x => x.Name)
                            .FirstOrDefault();
                    }
                    break;
                default:
                    break;
            }
            return result;
        }

        protected async Task UpdateHierachyToRequestAsync(IEnterpriseCommand request)
        {
            request.IsMisc = _signInManager.IsMisc;
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    //request.BusinessUnitId = _signInManager.BuId; // Don't use BuId on new feature
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    request.CurrentLocation = _signInManager.CurrentLocation;

                    var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
                    if (organizationTreeData == null)
                        return;

                    if (request.SubBuId != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.SubBuId.Value);
                        if (selectedNode != null)
                        {
                            request.ChildOrgs = selectedNode.Children.Select(x => new OrganizationNodeModel()
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            })
                                .ToList();
                            foreach (var child in request.ChildOrgs)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafOpuIds = HierarchyHelper.GetOpuLeafIds(childNode, true);
                            }
                        }
                    }
                    else if (request.CurrentLocation != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, _signInManager.CurrentLocation.Id);
                        if (selectedNode != null)
                        {
                            request.ChildLocations = selectedNode.Children.Select(x => new Core.Model.LocationModel
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            }).ToList();
                            foreach (var child in request.ChildLocations)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafLocationIds = HierarchyHelper.GetLocationLeafIds(childNode);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        // Update Hierachy To Request For Export Multiple Tab
        protected async Task UpdateHierachyToRequestMultipleTabAsync(BaseExportExcelMultipleTabCommand request)
        {
            request.IsMisc = _signInManager.IsMisc;
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    //request.BusinessUnitId = _signInManager.BuId; // Don't use BuId on new feature
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    request.CurrentLocation = _signInManager.CurrentLocation;

                    var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
                    if (organizationTreeData == null)
                        return;

                    if (request.SubBuId != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.SubBuId.Value);
                        if (selectedNode != null)
                        {
                            request.ChildOrgs = selectedNode.Children.Select(x => new OrganizationNodeModel()
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            })
                                .ToList();
                            foreach (var child in request.ChildOrgs)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafOpuIds = HierarchyHelper.GetOpuLeafIds(childNode, true);
                            }
                            foreach (var tabsetChild in request.Tabset)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == tabsetChild.ChildLocationId);
                                tabsetChild.ChildLocationLeafIds = HierarchyHelper.GetOpuLeafIds(childNode, true);
                            }
                        }
                    }
                    else if (request.CurrentLocation != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, _signInManager.CurrentLocation.Id);
                        if (selectedNode != null)
                        {
                            request.ChildLocations = selectedNode.Children.Select(x => new Core.Model.LocationModel
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            }).ToList();
                            foreach (var child in request.ChildLocations)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafLocationIds = HierarchyHelper.GetLocationLeafIds(childNode);
                            }
                            foreach (var tabsetChild in request.Tabset)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == tabsetChild.ChildLocationId);
                                tabsetChild.ChildLocationLeafIds = HierarchyHelper.GetLocationLeafIds(childNode);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        protected IQueryable<BaseExportExcelModel> SelectFieldsExport(IQueryable<BaseFilterExportExcelModel> query)
        {
            var queryResult = query.Select(d => new BaseExportExcelModel
            {
                Id = d.Id, // For Map Other Observers
                ReferenceNo = d.ReferenceNo,
                Observation = d.Observation,
                ObservationType = d.ObservationType,
                ParentChecklistNames = d.ParentChecklistNames,
                Description = d.Description,
                StopWork = d.StopWork,

                SWALevel = d.SWALevel,
                SWACategory = d.SWACategory,
                SWAPermitNo = d.SWAPermitNo,
                ActionTaken = d.ActionTaken,

                TypeOfSubmission = d.TypeOfSubmission,
                ObserverInsertedBy = d.ObserverInsertedBy,
                ObserverReporterId = d.ObserverReporterId,
                ObserverReporter = d.ObserverReporter,
                //HasOtherObservers = d.HasOtherObservers,
                //OtherObservers = d.OtherObservers,
                Company = d.Company,
                Department = d.Department,
                OracleCompanyName = d.OracleCompanyName,
                //SponsoringDepartment = d.SponsoringDepartment,
                ObservationDateTime = d.ObservationDateTime,
                SubmissionDateTime = d.SubmissionDateTime,
                BusinessUnit = d.BusinessUnit,
                Opu = d.Opu,
                ParentLocation = d.ParentLocation,
                Location = d.Location,
                ExactLocation = d.ExactLocation,
                Status = d.Status,
                EndorserName = d.EndorserName,
                ActivityNames = d.ActivityNames,
                //RejectedBy = d.RejectedBy,
                RejectedDateTime = d.RejectedDateTime,
                ReasonForRejection = d.ReasonForRejection,
                AnalyticDuplicate = d.AnalyticDuplicate,
                IsNearMiss = d.IsNearMiss,
                AnalyticUniquelyRejected = d.AnalyticUniquelyRejected,
                PotentialZeTo = d.PotentialZeTo,
                IllnessInjury = d.IllnessInjury,
                FireExplosion = d.FireExplosion,
                Lopc = d.Lopc,
                AnalyticSafe = d.AnalyticSafe,

                LocationId = d.LocationId,
                OpuId = d.OpuId,
                BuId = d.BuId
            });

            return queryResult;
        }

        protected IQueryable<BaseFilterExportExcelModel> ApplySearchFilter(IQueryable<BaseFilterExportExcelModel> query, BaseExportExcelCommand request, bool isFilterDate = true)
        {
            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
            query = query.Where(x => x.IsHideForUAUC != true);
            query = query.Where(x => !x.IsWFH);

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }
            if (request.IsAisc)
            {
                query = query.Where(x => x.AiscObservationSource != null);
            }

            return query;
        }

        protected IQueryable<BaseFilterActionItemExportExcelModel> ApplySearchFilter(IQueryable<BaseFilterActionItemExportExcelModel> query, BaseExportExcelCommand request, bool isFilterDate = true)
        {
            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
            query = query.Where(x => x.IsHideForUAUC != true);
            query = query.Where(x => !x.IsWFH);

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            return query;
        }

        //protected void MappingChecklistNames<T>(List<T> listReport) where T : BaseExportExcelModel
        //{
        //    var hasChecklistsReportIds = listReport.Where(d => d.HasChecklists).Select(d => d.Id).ToList();
        //    if (hasChecklistsReportIds.Any())
        //    {
        //        var checklistGroupByReports = unitOfWork.UAUCReportChecklistRepository.GetQuery(d => hasChecklistsReportIds.Contains(d.UAUCReportId))
        //            .GroupBy(d => d.UAUCReportId)
        //            .Select(grp => new
        //            {
        //                ReportId = grp.Key,
        //                ChecklistNames = grp.Select(rc => rc.Checklist.Name)
        //            })
        //            .ToList();
        //        foreach (var checklist in checklistGroupByReports)
        //        {
        //            var reportItem = listReport.FirstOrDefault(d => d.Id == checklist.ReportId);
        //            if (reportItem != null)
        //                reportItem.ChecklistNames = checklist.ChecklistNames;
        //        }
        //    }
        //}

        protected List<T> FilterByTabName<T>(IEnterpriseCommand request, List<T> results, ExportExcelMultySheetModel tabset) where T : IExportExcelTabSet
        {
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    results = results.Where(x => x.BuId == tabset.BuId).ToList();
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    results = results.Where(x => x.OpuId == tabset.OpuId).ToList();
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.SubBuId != null)
                    {
                        if (tabset.ChildLocationLeafIds.Any())
                            results = results.Where(x => tabset.ChildLocationLeafIds.Contains(x.OpuId)).ToList();
                        else
                            results = results.Where(x => tabset.ChildLocationId == x.OpuId).ToList();
                    }
                    else
                    {
                        if (tabset.ChildLocationLeafIds.Any())
                            results = results.Where(x => x.LocationId == tabset.ChildLocationId || tabset.ChildLocationLeafIds.Contains(x.LocationId.Value)).ToList();
                        else
                            results = results.Where(x => tabset.ChildLocationId == x.LocationId).ToList();
                    }
                    break;
            }

            return results.ToList();
        }

        //protected void MappingOtherObservers(List<BaseExportExcelModel> listReport)
        //{
        //    var hasOtherObserversReportIds = listReport.Where(d => d.HasOtherObservers).Select(d => d.Id).ToList();
        //    if (hasOtherObserversReportIds.Any())
        //    {
        //        var otherObservers = unitOfWork.UAUCReportOtherObserverRepository.GetQuery(d => hasOtherObserversReportIds.Contains(d.UAUCReportId))
        //            .GroupBy(d => d.UAUCReportId)
        //            .Select(grp => new
        //            {
        //                ReportId = grp.Key,
        //                OtherObservers = grp.OrderBy(oo => oo.InsertedAt)
        //                    .Select(oo => new OtherObserverInforModel
        //                    {
        //                        Name = oo.DisplayName,
        //                        IsRegisterUser = oo.IsRegisterUser
        //                    })
        //                    .Take(2)
        //            })
        //            .ToList();
        //        foreach (var otherObserver in otherObservers)
        //        {
        //            var reportItem = listReport.FirstOrDefault(d => d.Id == otherObserver.ReportId);
        //            if (reportItem != null)
        //                reportItem.OtherObservers = otherObserver.OtherObservers;
        //        }
        //    }
        //}
    }
}