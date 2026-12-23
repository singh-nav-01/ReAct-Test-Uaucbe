using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class BaseStatisticDashboardHandler : BaseHandler
    {
        protected readonly IApplicationSignInManager _signInManager;

        public BaseStatisticDashboardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        protected async Task UpdateHierachyToRequestAsync(StatisticDashboardBaseCommand request)
        {
            var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
            if (organizationTreeData == null)
                return;

            if (request.OrganizationId != null)
            {
                switch (request.OrganizationLevel)
                {
                    case Constant.EnterpriseType.BusinessUnit:
                        request.BuId = request.OrganizationId;
                        break;
                    case Constant.EnterpriseType.SubBusinessUnit:
                        request.SubBuId = request.OrganizationId;
                        break;
                    case Constant.EnterpriseType.OPU:
                        request.OpuId = request.OrganizationId;
                        break;
                }
            }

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
            else if (request.LocationId != null)
            {
                var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.LocationId.Value);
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
        }

        protected async Task UpdateHierachyToRequestAsync(UAUCReportSearchPopupCommand request)
        {
            var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
            if (organizationTreeData == null)
                return;

            if (request.OrganizationId != null)
            {
                switch (request.OrganizationLevel)
                {
                    case Constant.EnterpriseType.BusinessUnit:
                        request.BuId = request.OrganizationId;
                        break;
                    case Constant.EnterpriseType.SubBusinessUnit:
                        request.SubBuId = request.OrganizationId;
                        break;
                    case Constant.EnterpriseType.OPU:
                        request.OpuId = request.OrganizationId;
                        break;
                }
            }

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
            else if (request.LocationId != null)
            {
                var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.LocationId.Value);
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
        }


        protected IQueryable<UAUCStatisticDto> ApplyFilter(IQueryable<UAUCStatisticDto> query, StatisticDashboardBaseCommand request, bool isFilterDate = true)
        {
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);

            var opuIds = _signInManager.ListSelectedOpuIds;
            if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
            {
                opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
            }

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            query = query.Where(d => !string.IsNullOrEmpty(d.Status));
            query = query.Where(d => d.ObservationDateTime != null);

            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);

            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = DateTimeHelper.CombineDateAndTimeToDateTime(request.EndDate.Value.ToString("MM/dd/yyyy"), Constant.TimeEndDate);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }

            if (request.BuId != null || request.SubBuId != null || request.OpuId != null || request.LocationId != null)
            {
                if (request.BuId != null)
                    query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
                if (request.SubBuId != null)
                    if (request.OpuLeafIds.Any())
                        query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
                if (request.OpuId != null)
                    query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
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
            }
            //else if (request.OrganizationId != null)
            //{
            //    if (searchEnterprisePDT)
            //        query = query.Where(d => opuIds.Contains(d.OpuId) || d.OpuPdtId == currentOpuId || opuIds.Contains(d.OpuPdtId.Value));
            //    else
            //        query = query.Where(d => opuIds.Contains(d.OpuId));
            //}

            if (!string.IsNullOrEmpty(request.CompanyOid))
                query = query.Where(x => x.CompanyOid == request.CompanyOid);

            if (request.SponsoringDepartmentId != null)
                query = query.Where(x => x.SponsoringDepartmentId == request.SponsoringDepartmentId.Value);

            if (request.SubDepartmentId != null)
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);

            if(!string.IsNullOrEmpty(request.OracleCompanyName))
                query = query.Where(x => x.OracleCompanyName == request.OracleCompanyName);

            if (!string.IsNullOrEmpty(request.ObservationType))
            {
                var lstObservarionType = request.ObservationType.Split(',').ToList();

                var lstObservarionTypeTemp = new List<string>
                {
                    Constant.UAUC.HazardClassification.SafeAct,
                    Constant.UAUC.HazardClassification.UnsafeAct,
                    Constant.UAUC.HazardClassification.UnsafeCondition,
                    Constant.UAUC.HazardClassification.WorkFromHome
                };

                if (lstObservarionTypeTemp.All(x => lstObservarionType.Contains(x)))
                {
                    query = query.Where(x => x.IsSafeAct ||
                                             x.IsUnsafeAct ||
                                             x.IsUnsafeCondition ||
                                             x.IsWFH);
                }
                else
                {
                    if (lstObservarionTypeTemp.Where(x => x != Constant.UAUC.HazardClassification.WorkFromHome)
                                              .All(x => lstObservarionType.Contains(x)))
                    {
                        query = query.Where(x => x.IsSafeAct ||
                                                 x.IsUnsafeAct ||
                                                 x.IsUnsafeCondition);
                    }

                    else if (lstObservarionTypeTemp.Where(x => x != Constant.UAUC.HazardClassification.UnsafeCondition)
                                                   .All(x => lstObservarionType.Contains(x)))
                    {
                        query = query.Where(x => x.IsSafeAct ||
                                                 x.IsUnsafeAct ||
                                                 x.IsWFH);
                    }

                    else if (lstObservarionTypeTemp.Where(x => x != Constant.UAUC.HazardClassification.UnsafeAct)
                                                   .All(x => lstObservarionType.Contains(x)))
                    {
                        query = query.Where(x => x.IsSafeAct ||
                                                 x.IsUnsafeCondition ||
                                                 x.IsWFH);
                    }

                    else if (lstObservarionTypeTemp.Where(x => x != Constant.UAUC.HazardClassification.SafeAct)
                                                   .All(x => lstObservarionType.Contains(x)))
                    {
                        query = query.Where(x => x.IsUnsafeAct ||
                                                 x.IsUnsafeCondition ||
                                                 x.IsWFH);
                    }
                    else
                    {
                        #region SafeAct
                        if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.SafeAct,
                                                                                Constant.UAUC.HazardClassification.UnsafeAct
                                                                               }.Contains(x))
                            .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsSafeAct ||
                                                     x.IsUnsafeAct);
                        }

                        else if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.SafeAct,
                                                                                Constant.UAUC.HazardClassification.UnsafeCondition
                                                                               }.Contains(x))
                           .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsSafeAct ||
                                                     x.IsUnsafeCondition);
                        }

                        else if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.SafeAct,
                                                                                Constant.UAUC.HazardClassification.WorkFromHome
                                                                               }.Contains(x))
                            .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsSafeAct ||
                                                     x.IsWFH);
                        }
                        #endregion

                        #region UnsafeAct
                        else if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.UnsafeAct,
                                                                                Constant.UAUC.HazardClassification.UnsafeCondition
                                                                               }.Contains(x))
                            .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsUnsafeAct ||
                                                     x.IsUnsafeCondition);
                        }

                        else if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.UnsafeAct,
                                                                                Constant.UAUC.HazardClassification.WorkFromHome
                                                                               }.Contains(x))
                            .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsUnsafeAct ||
                                                     x.IsWFH);
                        }
                        #endregion

                        #region UnsafeCondition
                        else if (lstObservarionTypeTemp.Where(x => new List<string> {
                                                                                Constant.UAUC.HazardClassification.UnsafeCondition,
                                                                                Constant.UAUC.HazardClassification.WorkFromHome
                                                                               }.Contains(x))
                           .All(x => lstObservarionType.Contains(x)))
                        {
                            query = query.Where(x => x.IsUnsafeCondition ||
                                                     x.IsWFH);
                        }
                        #endregion

                        else
                        {
                            if (lstObservarionType.Contains(Constant.UAUC.HazardClassification.SafeAct))
                                query = query.Where(x => x.IsSafeAct);

                            else if (lstObservarionType.Contains(Constant.UAUC.HazardClassification.UnsafeAct))
                                query = query.Where(x => x.IsUnsafeAct);

                            else if (lstObservarionType.Contains(Constant.UAUC.HazardClassification.UnsafeCondition))
                                query = query.Where(x => x.IsUnsafeCondition);

                            else if (lstObservarionType.Contains(Constant.UAUC.HazardClassification.WorkFromHome))
                                query = query.Where(x => x.IsWFH);
                        }
                    }
                }

            }

            if (!string.IsNullOrEmpty(request.ReportStatus))
            {
                var lstReportStatus = request.ReportStatus.Split(',').ToList();
                query = query.Where(x => lstReportStatus.Contains(x.Status));
            }

            switch (request.ReportChannel)
            {
                case Constant.UAUC.ReportChannel.MobileApp:
                    query = query.Where(x => x.IsFromMobile.HasValue && x.IsFromMobile.Value);
                    break;
                case Constant.UAUC.ReportChannel.PublicForm:
                    query = query.Where(x => x.IsGeneratedByPublicForm.HasValue && x.IsGeneratedByPublicForm.Value);
                    break;
                case Constant.UAUC.ReportChannel.Web:
                    query = query.Where(x => (!x.IsGeneratedByPublicForm.HasValue || !x.IsGeneratedByPublicForm.Value)
                                                         && (!x.IsFromMobile.HasValue || !x.IsFromMobile.Value));
                    break;
            }

            return query;
        }

        protected IQueryable<UAUCReport> ApplyFilter(IQueryable<UAUCReport> query, StatisticDashboardBaseCommand request, bool isFilterDate = true)
        {
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);

            var opuIds = _signInManager.ListSelectedOpuIds;
            if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
            {
                opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
            }

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            query = query.Where(d => !string.IsNullOrEmpty(d.Status));
            query = query.Where(d => d.ObservationDateTime != null);
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }

                if (request.EndDate != null)
                {
                    var toDate = DateTimeHelper.CombineDateAndTimeToDateTime(request.EndDate.Value.ToString("MM/dd/yyyy"), Constant.TimeEndDate);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }

            if (request.BuId != null || request.SubBuId != null || request.OpuId != null || request.LocationId != null)
            {
                if (request.BuId != null)
                    query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
                if (request.SubBuId != null)
                    if (request.OpuLeafIds.Any())
                        query = query.Where(d => request.OpuLeafIds.Contains(d.MDEnterpriseId) || request.OpuLeafIds.Contains(d.MDEnterprisePdtId.Value));
                if (request.OpuId != null)
                    query = query.Where(d => d.MDEnterpriseId == request.OpuId || d.MDEnterprisePdtId == request.OpuId);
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
            }
            else if (request.OrganizationId != null)
            {
                if (searchEnterprisePDT)
                    query = query.Where(d => opuIds.Contains(d.MDEnterpriseId) || (d.MDEnterprisePdtId == currentOpuId) || opuIds.Contains(d.MDEnterprisePdtId.Value));
                else
                    query = query.Where(d => opuIds.Contains(d.MDEnterpriseId));
            }

            if (!string.IsNullOrEmpty(request.CompanyOid))
                query = query.Where(x => x.CompanyOid == request.CompanyOid);

            if (request.SponsoringDepartmentId != null)
                query = query.Where(x => x.SponsoringDepartmentId == request.SponsoringDepartmentId.Value);

            if (request.SubDepartmentId != null)
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);

            if (!string.IsNullOrEmpty(request.ObservationType))
            {
                switch (request.ObservationType)
                {
                    case Constant.UAUC.HazardClassification.SafeAct:
                        query = query.Where(x => x.IsSafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeAct:
                        query = query.Where(x => x.IsUnsafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeCondition:
                        query = query.Where(x => x.IsUnsafeCondition);
                        break;
                    case Constant.UAUC.HazardClassification.WorkFromHome:
                        query = query.Where(x => x.IsWFH);
                        break;
                    default: break;
                }
            }

            if (!string.IsNullOrEmpty(request.ReportStatus))
            {
                var lstReportStatus = request.ReportStatus.Split(',').ToList();
                query = query.Where(x => lstReportStatus.Contains(x.Status));
            }

            switch (request.ReportChannel)
            {
                case Constant.UAUC.ReportChannel.MobileApp:
                    query = query.Where(x => x.IsFromMobile.HasValue && x.IsFromMobile.Value);
                    break;
                case Constant.UAUC.ReportChannel.PublicForm:
                    query = query.Where(x => x.IsGeneratedByPublicForm.HasValue && x.IsGeneratedByPublicForm.Value);
                    break;
                case Constant.UAUC.ReportChannel.Web:
                    query = query.Where(x => (!x.IsGeneratedByPublicForm.HasValue || !x.IsGeneratedByPublicForm.Value)
                                                         && (!x.IsFromMobile.HasValue || !x.IsFromMobile.Value));
                    break;
            }

            return query;
        }

        protected IQueryable<UAUCStatisticDto> ApplyFilter(IQueryable<UAUCStatisticDto> query, UAUCReportSearchPopupCommand request, bool isFilterDate = true)
        {
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);

            var opuIds = _signInManager.ListSelectedOpuIds;
            if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
            {
                opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
            }

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            query = query.Where(d => d.ObservationDateTime != null);
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }

                if (request.EndDate != null)
                {
                    var toDate = DateTimeHelper.CombineDateAndTimeToDateTime(
                        request.EndDate.Value.ToString("MM/dd/yyyy"), Constant.TimeEndDate);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }

            if (request.BuId != null || request.SubBuId != null || request.OpuId != null || request.LocationId != null)
            {
                if (request.BuId != null)
                    query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
                if (request.SubBuId != null)
                    if (request.OpuLeafIds.Any())
                        query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
                if (request.OpuId != null)
                    query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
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
            }
            else if (request.OrganizationId != null)
            {
                if (searchEnterprisePDT)
                    query = query.Where(d => opuIds.Contains(d.OpuId) || d.OpuPdtId == currentOpuId || opuIds.Contains(d.OpuPdtId.Value));
                else
                    query = query.Where(d => opuIds.Contains(d.OpuId));
            }

            switch (request.ReportChannel)
            {
                case Constant.UAUC.ReportChannel.MobileApp:
                    query = query.Where(x => x.IsFromMobile.HasValue && x.IsFromMobile.Value);
                    break;
                case Constant.UAUC.ReportChannel.PublicForm:
                    query = query.Where(x => x.IsGeneratedByPublicForm.HasValue && x.IsGeneratedByPublicForm.Value);
                    break;
                case Constant.UAUC.ReportChannel.Web:
                    query = query.Where(x => (!x.IsGeneratedByPublicForm.HasValue || !x.IsGeneratedByPublicForm.Value)
                                                         && (!x.IsFromMobile.HasValue || !x.IsFromMobile.Value));
                    break;
            }

            return query;
        }

        protected List<RangeDaysByMonthModel> GetRangeDaysByMonth()
        {
            var rangeDays = new List<RangeDaysByMonthModel>()
            {
                new RangeDaysByMonthModel()
                {
                    StartDay = 1,
                    EndDay=  10
                },
                new RangeDaysByMonthModel()
                {
                    StartDay =  11,
                    EndDay=  20
                },
                new RangeDaysByMonthModel()
                {
                    StartDay =  21,
                    EndDay= 31
                },
            };

            return rangeDays;
        }

        protected async Task<List<SearchCriteriaModel>> GetSheetSearchCriteria(StatisticDashboardBaseCommand request)
        {
            var oracleCompanyName = string.Empty;
            if (!string.IsNullOrEmpty(request.CompanyOid))
                oracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(x => x.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();

            var departmentName = string.Empty;
            if (request.SponsoringDepartmentId != null)
                departmentName = await unitOfWork.MDLocationRepository.GetQuery(x => x.Id == request.SponsoringDepartmentId).Select(d => d.Name).FirstOrDefaultAsync();

            var subDepartmentName = string.Empty;
            if (request.SubDepartmentId != null)
                subDepartmentName = await unitOfWork.MDLocationRepository.GetQuery(x => x.Id == request.SubDepartmentId).Select(d => d.Name).FirstOrDefaultAsync();

            var lstSearchCriteria = new List<SearchCriteriaModel>()
            {
                new SearchCriteriaModel()
                {
                    SearchField = "Observation Type",
                    SearchValue = request.ObservationType
                },
                new SearchCriteriaModel()
                {
                    SearchField = "Report Status",
                    SearchValue = request.ReportStatus
                },
                new SearchCriteriaModel()
                {
                    SearchField = "From Date",
                    SearchValue = request.StartDate.HasValue ? request.StartDate.Value.ToString("dd MMM yyy") : null
                },
                new SearchCriteriaModel()
                {
                    SearchField = "To Date",
                    SearchValue =request.EndDate.HasValue ? request.EndDate.Value.ToString("dd MMM yyy") : null
                },
                new SearchCriteriaModel()
                {
                    SearchField = "Company",
                    SearchValue = oracleCompanyName
                },
                new SearchCriteriaModel()
                {
                    SearchField = "Department",
                    SearchValue = departmentName
                },
                new SearchCriteriaModel()
                {
                    SearchField = "Sub-department / Section",
                    SearchValue = subDepartmentName
                },
                new SearchCriteriaModel()
                {
                    SearchField = "Reporting Channel",
                    SearchValue = request.ReportChannel
                },
            };

            return lstSearchCriteria;
        }


        protected IQueryable<UAUCStatisticSearchEnterprise> ApplyFiterEnterprise(IQueryable<UAUCStatisticSearchEnterprise> query, StatisticDashboardBaseCommand request)
        {
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);

            var opuIds = _signInManager.ListSelectedOpuIds;
            if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
            {
                opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
            }

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.BuId != null || request.SubBuId != null || request.OpuId != null || request.LocationId != null)
            {
                if (request.BuId.HasValue)
                    query = query.Where(x => x.ListEnterpriseId.Contains(request.BuId.Value));

                if (request.SubBuId.HasValue)
                    query = query.Where(x => x.ListEnterpriseId.Contains(request.SubBuId.Value));

                if (request.OpuId.HasValue)
                    query = query.Where(x => x.ListEnterpriseId.Contains(request.OpuId.Value));

                if (request.LocationId != null)

                    query = query.Where(d => d.LocationId == request.LocationId);
            }
            else if (request.OrganizationId != null)
            {
                if (searchEnterprisePDT)
                    query = query.Where(d => opuIds.Intersect(d.ListEnterpriseId).Any());
                else
                    query = query.Where(d => opuIds.Intersect(d.ListEnterpriseId).Any());
            }

            return query;
        }
    }
}
