using Petronas.Core.Common;
using Petronas.Workflow.Model;
using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class ActionItemRecommendedViewModel : BaseWorkflowViewModel
    {
        public Guid ActionItemId { get; set; }

        public Guid LocationId { get; set; }

        public bool IsORCF { get; set; }

        public string ShortNameLocation { get; set; }

        public string InsertedAtDisplay
        {
            get { return InsertedAt.HasValue ? InsertedAt.Value.ToString(Constant.DateFormat) : string.Empty; }
        }
    }
}
