using FluentValidation;
using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.AISC
{
    public class AiscUaucCreateCommand : ICommand
    {
        public DateTime ObservationDateTime { get; set; }

        public Guid LocationId { get; set; }

        public string ExactLocation { get; set; }

        public string Observation { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public bool? StopWork { get; set; }

        public string Company { get; set; }

        public List<Guid> ActivityIds { get; set; }

        public List<Guid> ChecklistIds { get; set; }

        public bool IsProcessSafety { get; set; }

        public int? NumberOfPeopleObserved { get; set; }

        public string ActivityPerformedBy { get; set; }
        public Guid? DepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
        public List<AiscUploadDocumentCommand> Attachments { get; set; }
        public string AiscAttachment { get; set; }
    }

    public class AiscUploadDocumentCommand : ICommand
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileType { get; set; }
        public string FileContent { get; set; }
        public bool IsDeletable { get; set; }
    }


    public class AiscUaucCreateValidator : AbstractValidator<AiscUaucCreateCommand>
    {
        public AiscUaucCreateValidator()
        {
            RuleFor(t => t.Observation).NotEmpty();
            RuleFor(t => t.ObservationDateTime).GreaterThan(DateTime.Now.Date.AddDays(-7))
                .LessThan(DateTime.Now);
            RuleFor(t => t.NumberOfPeopleObserved).GreaterThanOrEqualTo(0);
            RuleFor(t => t.LocationId).NotEqual(Guid.Empty);
            RuleFor(t => t.ExactLocation).NotEmpty();
            RuleFor(t => t.CorrectionImmediateAction).NotEmpty();
            RuleFor(t => t.ActivityPerformedBy).NotEmpty();
            RuleFor(t => t.ChecklistIds).Must(t => t.Count >= 1).WithMessage("Please input at least 1 checklist");
        }
    }
}
