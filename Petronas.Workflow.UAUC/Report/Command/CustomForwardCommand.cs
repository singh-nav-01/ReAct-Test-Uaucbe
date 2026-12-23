using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomForwardCommand : WorkflowStateCommandBase
    {
        public CustomForwardCommand(IComponentContext container) : base(container)
        {
        }

        #region Methods
        public override async Task<bool> AllowedCommand()
        {
            var opuIds = new List<Guid>();
            var tenantCare = ConfigurationManager.AppSettings[Constant.Configuration.EnterpriseTenantCare];
            var enterprise = UnitOfWork.MDEnterpriseRepository.GetQuery();
            var mdEnterpriseId = Guid.Parse(Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId")));

            if (string.IsNullOrEmpty(tenantCare))
            {
                var ent = enterprise.FirstOrDefault(c => c.Id == mdEnterpriseId);
                if (ent.IsTenantCare.HasValue && ent.IsTenantCare.Value)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                char[] delimiters = new char[] { ',' };
                string[] opuNames = tenantCare.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                foreach (string opu in opuNames)
                {
                    var ent = enterprise.FirstOrDefault(c => c.Name == opu);
                    if (ent != null)
                    {
                        opuIds.Add(ent.Id);
                    }
                }

                if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        #endregion
    }
}
