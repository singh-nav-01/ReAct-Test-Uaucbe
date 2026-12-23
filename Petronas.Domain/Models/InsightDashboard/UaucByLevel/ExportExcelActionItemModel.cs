using Petronas.Core.Common;
using Petronas.Core.Helpers.CustomAttributes;
using System;

namespace Petronas.Domain.Models
{
    public class ExportExcelActionItemModel
    {
        public Guid Id { get; set; }
        public string ReportRefNo { get; set; }
        public int RunningNumber { get; set; }

        [ExcelHeader("Action Item Id", 10)]
        public string ActionItemId
        {
            get
            {
                return string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, ReportRefNo, RunningNumber);
            }
        }

        [ExcelHeader("Action Item Description", 20)]
        public string Description { get; set; }

        [ExcelHeader("Status", 30)]
        public string Status { get; set; }

        [ExcelHeader("Due Date", 40)]
        public string DueDateDisplay => DueDate.HasValue ? DueDate.Value.ToString(Constant.DateFormatExcel) : string.Empty;

        public DateTime? DueDate { get; set; }

        [ExcelHeader("Has Been Overdue For", 50)]
        public string HasBeenOverdueFor
        {
            get
            {
                if (this.DueDate != null)
                {
                    if (this.DueDate >= DateTime.Today)
                        return "";

                    return (DateTime.Today - this.DueDate.Value).Days + " day(s)";
                }

                return "";
            }
        }

        [ExcelHeader("Action Party", 60)]
        public string ActionPartyEmail { get; set; }

        [ExcelHeader("Completion Date", 65)]
        public string CompletionDate =>
            CompletedDate.HasValue ? CompletedDate.Value.ToString(Constant.DateFormatExcel) : string.Empty;

        [ExcelHeader("Action Verifier", 70)]
        public string ActionVerifierEmail { get; set; }

        [ExcelHeader("Verification Date", 80)]
        public string VerificationDate => Status == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified
            ? UpdatedAt.ToString(Constant.DateFormatExcel)
            : string.Empty;

        public DateTime UpdatedAt { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}
