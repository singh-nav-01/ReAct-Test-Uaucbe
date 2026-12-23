using FluentValidation;
using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.AFWE
{
    public class AfweUaucCreateCommand : ICommand
    {
        public DateTime ObservationDateTime { get; set; }

        public Guid LocationId { get; set; }

        public string ExactLocation { get; set; }

        public string Observation { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public bool? StopWork { get; set; }

        public string Company { get; set; }

        //public List<Guid> ActivityIds { get; set; }

        public List<Guid> ChecklistIds { get; set; }

        public bool IsProcessSafety { get; set; }

        //public int? NumberOfPeopleObserved { get; set; }

        //public string ActivityPerformedBy { get; set; }
        public Guid? DepartmentId { get; set; }
        public List<AfweUploadDocumentCommand> Attachments { get; set; }
        public Guid? LevelId { get; set; }
        public Guid? SwaCategoryId { get; set; }
        public bool? PtwRelated { get; set; }
        public string PtwNumber { get; set; }
        public Guid? EndorserId { get; set; }
        public Guid? ResumptionAuthorityId { get; set; }

        public List<AfweUploadDocumentCommand> StopWorkAttachments { get; set; }
    }

    public class AfweUploadDocumentCommand : ICommand
    {
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileContent { get; set; }
    }


    public class AfweUaucCreateValidator : AbstractValidator<AfweUaucCreateCommand>
    {
        public AfweUaucCreateValidator()
        {
            RuleFor(t => t.Observation).NotEmpty();
            RuleFor(t => t.ObservationDateTime).GreaterThan(DateTime.Now.Date.AddDays(-7))
                .LessThan(DateTime.Now);
            RuleFor(t => t.LocationId).NotEqual(Guid.Empty);
            RuleFor(t => t.ExactLocation).NotEmpty();
            RuleFor(t => t.CorrectionImmediateAction).NotEmpty();
            RuleFor(t => t.ChecklistIds).Must(t => t.Count >= 1).WithMessage("Please input at least 1 checklist");
            RuleFor(t => t.LevelId).NotNull().NotEmpty().When(t => t.StopWork == true);
            RuleFor(t => t.SwaCategoryId).NotNull().NotEmpty().When(t => t.StopWork == true);
            RuleFor(t => t.PtwNumber).NotNull().NotEmpty().When(t => t.PtwRelated == true);
            RuleFor(t => t.EndorserId).NotNull().NotEmpty().When(t => !t.LevelId.HasValue);
            RuleFor(t => t.StopWorkAttachments).NotNull().NotEmpty().When(t => t.StopWork == true);
        }
    }
}
