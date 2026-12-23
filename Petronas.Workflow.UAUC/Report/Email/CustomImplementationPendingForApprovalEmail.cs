using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Email
{
    public class CustomImplementationPendingForApprovalEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomImplementationPendingForApprovalEmail(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"])) ? "Upstream" : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());
            if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }
            return true;
        }

        protected override async Task<object> GetEmailModel()
        {
            string tenantCareWorkingHours = ConfigurationManager.AppSettings["TenantCareWorkingHours"];
            string urgentContact = ConfigurationManager.AppSettings["UrgentContact"];

            string url = ConfigurationManager.AppSettings["ClientURL"];

            var reporterName = GetPropValue(WorkflowExecutionParam.UpdatingData, "Reporter") != null
                   ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Reporter").ToString()
                   : string.Empty;

            ApplicationUser reporter = null;
            var reporterId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "ReporterId"));
            if (!string.IsNullOrEmpty(reporterId))
            {
                var reporterGuid = Guid.Parse(reporterId);
                reporter = await UnitOfWork.UserRepository.GetByIdAsync(reporterGuid);
            }
            else
            {
                var insertedId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById"));
                if (!string.IsNullOrEmpty(insertedId))
                {
                    var insertedGuid = Guid.Parse(insertedId);
                    reporter = await UnitOfWork.UserRepository.GetByIdAsync(insertedGuid);
                }
            }

            MDLocation location = null;
            var locationId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "LocationId"));
            if (!string.IsNullOrEmpty(locationId))
            {
                var locationGuid = Guid.Parse(locationId);
                location = await UnitOfWork.MDLocationRepository.GetByIdAsync(locationGuid);
            }

            var submitDate = GetPropValue(WorkflowExecutionParam.UpdatingData, "SubmittedDate") != null
                                ? DateTime.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "SubmittedDate").ToString())
                                : (DateTime?)null;

            var resumptionAuthorityId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "ResumptionAuthorityId")) ?? string.Empty;
            var resumptionAuthorityUserName = string.Empty;
            if (!string.IsNullOrEmpty(resumptionAuthorityId))
            {
                var partUserGuid = Guid.Parse(resumptionAuthorityId);
                resumptionAuthorityUserName = (await UnitOfWork.UserRepository.GetByIdAsync(partUserGuid))?.DisplayName;
            }

            var model = new
            {
                InsertedById = GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById").ToString()
                    : string.Empty,
                EndorserUserId = GetPropValue(WorkflowExecutionParam.UpdatingData, "EndorserUserId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "EndorserUserId").ToString()
                    : string.Empty,
                ResumptionAuthorityId = resumptionAuthorityId,
                ResumptionAuthority = resumptionAuthorityUserName,
                Link = url + "/web/uauc-report/details/" + WorkflowExecutionParam.RecordId,
                ReportNo = WorkflowExecutionParam.ReferenceNo,

                ActionDate = DateTime.Now.ToUniversalTime().ConvertToLocalTimeString(Constant.DateTimeFormat),
                Task = "Require Approving/ Reverting/ Rejecting",
                ActionBy = SignInManager.CurrentUser != null ?
                                        !string.IsNullOrEmpty(SignInManager.CurrentUser.DisplayName) ?
                                        SignInManager.CurrentUser.DisplayName : SignInManager.CurrentUserName : string.Empty,
                Remarks = !string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? WorkflowExecutionParam.UserRemark : string.Empty,
                Status = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,

                Observation = GetPropValue(WorkflowExecutionParam.UpdatingData, "Observation") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Observation").ToString()
                    : string.Empty,

                ObservationDateTime = GetPropValue(WorkflowExecutionParam.UpdatingData, "ObservationDateTime") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ObservationDateTime").ToString()
                    : string.Empty,

                ExactLocation = GetPropValue(WorkflowExecutionParam.UpdatingData, "ExactLocation") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ExactLocation").ToString()
                    : string.Empty,
                Location = location != null ? location.Name : string.Empty,

                Reporter = !string.IsNullOrEmpty(reporterName) ? reporterName : reporter != null ? reporter.DisplayName != null ? reporter.DisplayName : string.Empty : string.Empty,
                ReporterMobile = reporter != null ? reporter.PhoneNumber != null ? reporter.PhoneNumber : string.Empty : string.Empty,
                ReporterEmail = reporter != null ? reporter.Email != null ? reporter.Email : string.Empty : string.Empty,

                TenantCareWorkingHours = tenantCareWorkingHours != null ? tenantCareWorkingHours : string.Empty,
                UrgentContact = urgentContact != null ? urgentContact : string.Empty,

                TenantCareUserId = GetPropValue(WorkflowExecutionParam.UpdatingData, "TenantCareUserId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "TenantCareUserId").ToString()
                    : string.Empty,
                ObservationType = GetPropValue(WorkflowExecutionParam.UpdatingData, "HazardClassification") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "HazardClassification").ToString()
                    : string.Empty,
                OverdueTask = submitDate.HasValue ? (DateTime.Now - submitDate.Value).TotalDays : 0,
            };

            WorkflowExecutionParam.ParamDatas["Model"] = model;
            return WorkflowExecutionParam.ParamDatas;
        }

        protected override async Task<List<Guid>> GetAttachmentIds()
        {
            return new List<Guid>();
        }

        protected override bool IsSendToAllInOneEmail()
        {
            return true;
        }
    }
}
