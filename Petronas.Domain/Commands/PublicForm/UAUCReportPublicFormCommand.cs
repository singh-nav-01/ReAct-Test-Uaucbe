using System;
using System.Collections.Generic;
using Petronas.Domain.Commands.UAUC;

namespace Petronas.Domain.Commands
{
    public class UAUCReportPublicFormCommand
    {
        public Guid? CaptchaId { get; set; }

        public string CaptchaValue { get; set; }

        public string AccessKey { get; set; }

        public Guid QrCodeId { get; set; }

        public Guid Id { get; set; }

        public string CompanyOid { get; set; }

        public Guid OpuId { get; set; }

        public List<Guid> LocationIds { get; set; }

        public string ObservationType { get; set; }

        public DateTime ObservationDateTime { get; set; }

        public string ObservationOnlyTime { get; set; }

        public List<CheckListWithRemarkCommand> ObservationChecklistIds { get; set; }

        public string Observation { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public string ActionTaken { get; set; }

        public bool IsStopWork { get; set; }

        public string ObserverEmail { get; set; }

        public string Reporter { get; set; }

        public bool? IsResolveMySelf { get; set; }

        public bool PtwRelated { get; set; }

        public string PtwNumber { get; set; }

        public int? NumberOfPeopleObserved { get; set; }

        public Guid? LevelId { get; set; }

        public Guid? ActivityId { get; set; }

        public string ActivityPerformedBy { get; set; }

        public bool? IsZezoViolation { get; set; }

        public Guid? ZetoRuleId { get; set; }
    }
}
