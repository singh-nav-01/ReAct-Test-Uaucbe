using Autofac;
using log4net;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Email
{
    public class CustomImplementationClosureVendorHseEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomImplementationClosureVendorHseEmail(IComponentContext context) : base(context)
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
            var isUnsafeCondition = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition") != null
                   ? Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition"))
                   : false;

            var isHse = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsHse") != null
                   ? Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsHse"))
                   : false;

            return isUnsafeCondition && isHse;
        }

        protected override async Task<object> GetEmailModel()
        {
            return WorkflowExecutionParam.ParamDatas;
        }

        protected override async Task<List<Guid>> GetAttachmentIds()
        {
            var attachtment = await StorageUnitOfWork.AttachmentRepository.GetQuery().Where(c => c.ReferenceId == WorkflowExecutionParam
             .RecordId).Select(c => c.Id).ToListAsync();
            return attachtment;
        }

        protected override bool IsSendToAllInOneEmail()
        {
            return true;
        }

        protected override async Task<List<string>> GetEmails()
        {
            var emails = new List<string>();
            var locationId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "LocationId"));
            if (!string.IsNullOrEmpty(locationId))
            {
                var locationGuid = Guid.Parse(locationId);

                var lstLocationIds = new List<Guid>()
                {
                    locationGuid
                };

                var locationIds = WorkflowUaucHelper.GetParentLocation(UnitOfWork, lstLocationIds, locationGuid);

                foreach (var item in locationIds)
                {
                    var location = await UnitOfWork.MDLocationRepository.GetByIdAsync(item);
                    if (location != null && !string.IsNullOrEmpty(location.EmailTenantCare))
                    {
                        char[] delimiters = new char[] { ';' };
                        string[] tenantcares = location.EmailTenantCare.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string email in tenantcares)
                        {
                            emails.Add(email);
                        }
                        return emails;
                    }
                }
            }

            return emails;
        }
    }
}
