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
    public class CustomImplementationClosedEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomImplementationClosedEmail(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream =
                string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]))
                    ? "Upstream"
                    : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);

            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId =
                Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());


            if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }

            var isNearMiss = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsNearMiss") != null
                  ? Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsNearMiss"))
                  : false;

            return !isNearMiss;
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

            WorkflowExecutionParam.UserRemark = !string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark)
                                        ? WorkflowExecutionParam.UserRemark
                                        : GetPropValue(WorkflowExecutionParam.UpdatingData, "ClosureRemark") != null
                                                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ClosureRemark").ToString()
                                                    : string.Empty;

            var isSafeAct = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsSafeAct") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsSafeAct").ToString());

            var isUnsafeAct = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeAct") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeAct").ToString());

            var isUnsafeCondition = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition").ToString());

            var isWFH = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsWFH") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsWFH").ToString());

            var observationType = string.Empty;
            if (isSafeAct)
                observationType = Constant.UAUC.HazardClassification.SafeAct;

            if (isUnsafeAct)
                observationType = Constant.UAUC.HazardClassification.UnsafeAct;

            if (isUnsafeCondition)
                observationType = Constant.UAUC.HazardClassification.UnsafeCondition;

            if (isWFH)
                observationType = Constant.UAUC.HazardClassification.WorkFromHome;

            var model = new
            {
                InsertedById = GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById").ToString()
                    : string.Empty,
                EndorserUserId = GetPropValue(WorkflowExecutionParam.UpdatingData, "EndorserUserId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "EndorserUserId").ToString()
                    : string.Empty,
                ResumptionAuthorityId = GetPropValue(WorkflowExecutionParam.UpdatingData, "ResumptionAuthorityId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ResumptionAuthorityId").ToString()
                    : string.Empty,
                Link = url + "/web/uauc-report/details/" + WorkflowExecutionParam.RecordId,
                ReportNo = WorkflowExecutionParam.ReferenceNo,

                ActionDate = DateTime.Now.ToUniversalTime().ConvertToLocalTimeString(Constant.DateTimeFormat),
                Task = string.Empty,
                ActionBy = SignInManager.CurrentUser != null ?
                                        !string.IsNullOrEmpty(SignInManager.CurrentUser.DisplayName) ?
                                        SignInManager.CurrentUser.DisplayName : SignInManager.CurrentUserName : string.Empty,
                Remarks = !string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? WorkflowExecutionParam.UserRemark : string.Empty,
                Status = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed,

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
                ObservationType = observationType,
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
