using System;
using System.Collections.Generic;

namespace Petronas.Workflow.Model
{
    public class WorkflowParamBase
    {
        public Guid RecordId { get; set; }
        public Dictionary<string, object> ParamDatas { get; set; }
        public object UpdatingData { get; set; }

    }
}