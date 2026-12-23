using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Parameter
{
    public class CustomParam : WorkflowParamBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomParam(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Param ");
        }

        public override async Task<object> DataModel()
        {
            ilog.Info("Init param model ");

            string tenantCareWorkingHours = ConfigurationManager.AppSettings["TenantCareWorkingHours"];
            string urgentContact = ConfigurationManager.AppSettings["UrgentContact"];

            string url = ConfigurationManager.AppSettings["ClientURL"];
            //var task = UnitOfWork.WorkflowTaskViewRepository.GetQuery()
            //    .Where(t => t.RecordId == WorkflowExecutionParam.RecordId)
            //    .OrderByDescending(t => t.InsertedAt)
            //    .FirstOrDefault();

            var reporterName = GetPropValue(WorkflowExecutionParam.UpdatingData, "Reporter") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Reporter").ToString()
                : string.Empty;

            // ApplicationUser reporter = null;

            var user = UnitOfWork.UserRepository.GetQuery().Select(u => new
            {
                u.Id,
                u.DisplayName,
                u.Email,
                u.PhoneNumber
            });

            var reporterId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "ReporterId"));
            if (!string.IsNullOrEmpty(reporterId))
            {
                var reporterGuid = Guid.Parse(reporterId);
                // reporter = await UnitOfWork.UserRepository.GetByIdAsync(reporterGuid);
                user = user.Where(u => u.Id == reporterGuid);
            }
            else
            {
                var insertedId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "InsertedById"));
                if (!string.IsNullOrEmpty(insertedId))
                {
                    var insertedGuid = Guid.Parse(insertedId);
                    // reporter = await UnitOfWork.UserRepository.GetByIdAsync(insertedGuid);
                    user = user.Where(u => u.Id == insertedGuid);
                }
            }

            var reporter = await user.FirstOrDefaultAsync();

            MDLocation location = null;
            var locationId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "LocationId"));
            if (!string.IsNullOrEmpty(locationId))
            {
                var locationGuid = Guid.Parse(locationId);
                location = await UnitOfWork.MDLocationRepository.GetByIdAsync(locationGuid);
            }

            EnumerationItem level = null;
            var levelId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "LevelId"));
            if (!string.IsNullOrEmpty(levelId))
            {
                var levelGuid = Guid.Parse(levelId);
                level = UnitOfWork.EnumerationItemRepository.GetQuery().FirstOrDefault(c => c.Id == levelGuid);
            }

            var isSafeAct = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsSafeAct") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsSafeAct").ToString());

            var isUnsafeAct = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeAct") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeAct").ToString());

            var isUnsafeCondition = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition").ToString());

            var isWFH = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsWFH") != null && Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsWFH").ToString());

            bool isUnsafeActLevel23 = isUnsafeAct && level != null && (level.Name.Contains("Level 2") || level.Name.Contains("Level 3"));

            var observationType = string.Empty;
            if (isSafeAct)
                observationType = Constant.UAUC.HazardClassification.SafeAct;

            if (isUnsafeAct)
                observationType = Constant.UAUC.HazardClassification.UnsafeAct;

            if (isUnsafeCondition)
                observationType = Constant.UAUC.HazardClassification.UnsafeCondition;

            if (isWFH)
                observationType = Constant.UAUC.HazardClassification.WorkFromHome;

            var submitDate = GetPropValue(WorkflowExecutionParam.UpdatingData, "SubmittedDate") != null
                                ? DateTime.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "SubmittedDate").ToString())
                                : (DateTime?)null;

            var endorserUserId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "EndorserUserId")) ?? string.Empty;
            var endorserUserName = string.Empty;
            if (!string.IsNullOrEmpty(endorserUserId))
            {
                var partUserGuid = Guid.Parse(endorserUserId);
                endorserUserName = (await UnitOfWork.UserRepository.GetByIdAsync(partUserGuid))?.DisplayName;
            }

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
                EndorserUserId = endorserUserId,
                EndorserUser = endorserUserName,
                ResumptionAuthorityId = GetPropValue(WorkflowExecutionParam.UpdatingData, "ResumptionAuthorityId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ResumptionAuthorityId").ToString()
                    : string.Empty,
                ResumptionAuthority = resumptionAuthorityUserName,
                Link = url + "/web/uauc-report/details/" + WorkflowExecutionParam.RecordId,
                ReportNo = WorkflowExecutionParam.ReferenceNo,
                Task = string.Empty,
                ActionBy =
                        SignInManager.CurrentUser != null ?
                            !string.IsNullOrEmpty(SignInManager.CurrentUser.DisplayName) ?
                                SignInManager.CurrentUser.DisplayName : SignInManager.CurrentUserName : string.Empty,
                ActionDate = DateTime.Now.ToUniversalTime().ConvertToLocalTimeString(Constant.DateTimeFormat),
                Remarks = !string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? WorkflowExecutionParam.UserRemark : string.Empty,
                Status = WorkflowExecutionParam.NextStatus,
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
                OverdueTask = submitDate.HasValue ? (DateTime.Now - submitDate.Value).TotalDays : 0,
            };

            return model;
        }


    }
}
