using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportViewCommand : SearchCommand
    {
        public int ReportName { get; set; }
        public int FromMonth { get; set; }
        public int ToMonth { get; set; }
        public int InYear { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? ObserverCategoryId { get; set; }
        public string Reporter { get; set; }

        [JsonProperty("locationIds")]
        public List<Guid> LocationIds { get; set; }

        public bool IsExport { get; set; } = false;
    }
}
