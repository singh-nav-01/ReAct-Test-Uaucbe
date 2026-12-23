using Autofac;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomSubmitCommand : WorkflowStateCommandBase
    {
        public CustomSubmitCommand(IComponentContext container) : base(container)
        {
        }

        public override async Task<string> GetNextCustomStateInternalName()
        {
            var entity = UnitOfWork.UAUCReportRepository.GetById(WorkflowExecutionParam.RecordId);
            var enableSwaCategory = ConfigurationManager.AppSettings["EnableSwaCategory"];

            if (!string.IsNullOrEmpty(enableSwaCategory) && enableSwaCategory == "True")
            {
                var level = await UnitOfWork.EnumerationItemRepository.GetQuery().Where(c => c.Id == entity.LevelId)
                    .Select(t => t.Name).FirstOrDefaultAsync();
                var lstApprovalLevels = new List<string>
                {
                    "Level 2",
                    "Level 3",
                };
                var isApprovalFlow = !string.IsNullOrEmpty(level) && lstApprovalLevels.Any(t => level.Contains(t));
                if (isApprovalFlow && !entity.IsSafeAct)
                {
                    return Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval;
                }

                if (entity.IsUnsafeCondition || entity.IsNearMiss)
                {
                    return Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement;
                }

                return string.Empty;
            }

            if (entity.IsUnsafeCondition || entity.IsNearMiss)
            {
                return Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement;
            }

            return string.Empty;
        }

        public override async Task<string> PostCommandExecution()
        {
            var entity = await UnitOfWork.UAUCReportRepository.GetByIdAsync(WorkflowExecutionParam.RecordId);
            entity.SubmittedDate = DateTime.Now;

            if (!entity.IsUnsafeCondition)
                entity.EndorsedDate = DateTime.Now;

            return string.Empty;
        }
    }
}
