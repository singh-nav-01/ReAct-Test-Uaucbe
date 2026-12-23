using Petronas.Core.Common;
using Petronas.Workflow.Model;
using System;

namespace Petronas.Domain.ViewModel.FindingActionItem
{
    public class FindingViewModel : BaseWorkflowViewModel
    {
        public int RunningNumber { get; set; }

        public string FindingNumber
        {
            get
            {
                return RunningNumber > 0
                    ? string.Format(Constant.UAUC.ReferenceNoFormat.FindingNo, UAUCReportNo, RunningNumber)
                    : Constant.System.SystemGeneratedOnSave;
            }
        }

        public Guid FindingCategoryId { get; set; }

        public string FindingCategory { get; set; }

        public string UAUCReportNo { get; set; }

        public int TotalActionItem { get; set; }

        public string FindingDetails { get; set; }

        public Guid? WorkflowInstanceId { get; set; }

        public Guid UAUCReportId { get; set; }

        public bool CanDelete { get; set; }

        public string Status { get; set; }
        public Guid? EndorserId { get; set; }
        public Guid MDEnterpriseId { get; set; }

    }
}
