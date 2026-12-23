using Petronas.Core.Helpers.CustomAttributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Models
{
    public class ExportUaucReportModel
    {
        public ExportUaucReportModel()
        {
            Checklists = new List<string>();
        }

        public Guid Id { get; set; }

        [ExcelHeader("Reference No.", 10)]
        public string ReportNo { get; set; }

        [ExcelHeader("Type Of Submission", 20)]
        public string TypeOfSubmission { get; set; }

        [ExcelHeader("Observation", 30)]
        public string Observation { get; set; }

        [ExcelHeader("Classification", 40)]
        public string HazardClassification { get; set; }

        [ExcelHeader("Description", 50)]
        public string HazardDescription { get; set; }

        public bool? StopWork { get; set; }

        [ExcelHeader("Stop Work", 60)]
        public string StopWorkExtend
        {
            get
            {
                if (StopWork != null)
                    return StopWork.Value ? "Yes" : "No";

                return string.Empty;
            }
        }

        [ExcelHeader("Reporter/Observer Name", 70)]
        public string Reporter { get; set; }

        [ExcelHeader("Email Address Reporter", 80)]
        public string EmailReporter { get; set; }

        public IEnumerable<OtherObserverInfoModel> OtherObservers { get; set; }

        [ExcelHeader("Other Observer #1 (Registered User - Yes/No)", 90)]
        public string RegisterOtherObserver1
        {
            get
            {
                var firstObserver = OtherObservers.FirstOrDefault();
                if (firstObserver != null)
                    return firstObserver.IsRegisterUser ? "Yes" : "No";

                return null;
            }
        }

        [ExcelHeader("Other Observer #1 (Other Observer Name)", 100)]
        public string OtherObserver1
        {
            get
            {
                var firstObserver = OtherObservers.FirstOrDefault();
                if (firstObserver != null)
                    return firstObserver.DisplayName;

                return null;
            }
        }

        [ExcelHeader("Email Other Observer 1", 110)]
        public string EmailOtherObserver1
        {
            get
            {
                var firstObserver = OtherObservers.FirstOrDefault();
                if (firstObserver != null)
                    return firstObserver.Email;

                return null;
            }
        }

        [ExcelHeader("Other Observer #2 (Registered User - Yes/No)", 120)]
        public string RegisterOtherObserver2
        {
            get
            {
                var secondObserver = OtherObservers.Skip(1).FirstOrDefault();
                if (secondObserver != null)
                    return secondObserver.IsRegisterUser ? "Yes" : "No";

                return null;
            }
        }

        [ExcelHeader("Other Observer #2 (Other Observer Name)", 130)]
        public string OtherObserver2
        {
            get
            {
                var secondObserver = OtherObservers.Skip(1).FirstOrDefault();
                if (secondObserver != null)
                    return secondObserver.DisplayName;

                return null;
            }
        }

        [ExcelHeader("Email Other Observer 2", 140)]
        public string EmailOtherObserver2
        {
            get
            {
                var secondObserver = OtherObservers.Skip(1).FirstOrDefault();
                if (secondObserver != null)
                    return secondObserver.Email;

                return null;
            }
        }
        [ExcelHeader("Company", 150)]
        public string OracleCompanyName { get; set; }
        public string Department { get; set; }

        [ExcelHeader("Department", 150)]
        public string SponsoringDepartment { get; set; }

        //[ExcelHeader("Company/Department", 150)]
        //public string DepartmentExtend
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(OracleCompanyName))
        //            return OracleCompanyName;

        //        if (!string.IsNullOrEmpty(SponsoringDepartment))
        //            return SponsoringDepartment;

        //        if (!string.IsNullOrEmpty(Department))
        //            return Department;

        //        return string.Empty;
        //    }
        //}

        [ExcelHeader("Sub-Department/Section", 165)]
        public string SubDepartment { get; set; }

        [ExcelHeader("Resolved myself", 170)]
        public string ResolveMyself { get; set; }

        [ExcelHeader("Correction/ Immediate Action", 170)]
        public string CorrectionImmediateAction { get; set; }

        [ExcelHeader("Action Taken", 180)]
        public string ActionTaken { get; set; }

        [ExcelHeader("Activity Performed By", 190)]
        public string ActivityPerformedBy { get; set; }

        [ExcelHeader("Activity Company", 195)]
        public string Company { get; set; }

        [ExcelHeader("Activity", 200)]
        public string Activity { get; set; }

        public DateTime? ObservationDateTime { get; set; }
        [ExcelHeader("Observation Date", 210)]
        public string ObservationDateTimeExtend
        {
            get
            {
                return ObservationDateTime != null ? ObservationDateTime.Value.ToString("M/dd/yyyy h:mm:ss tt") : string.Empty;
            }
        }

        public DateTime? SubmittedDate { get; set; }
        [ExcelHeader("Submission Date", 220)]
        public string SubmittedDateExtend
        {
            get
            {
                return SubmittedDate != null ? SubmittedDate.Value.ToString("M/dd/yyyy h:mm:ss tt") : string.Empty;
            }
        }

        [ExcelHeader("Parent Location", 230)]
        public string ParentLocation { get; set; }

        [ExcelHeader("Location", 240)]
        public string LocationName { get; set; }

        [ExcelHeader("Exact Location", 250)]
        public string ExactLocation { get; set; }

        [ExcelHeader("Report Status", 260)]
        public string Status { get; set; }
        [ExcelHeader("Closure Remark", 261)]
        public string ClosureRemark { get; set; }

        [ExcelHeader("Endorser Name", 270)]
        public string EndorserUserName { get; set; }

        public List<string> Checklists { get; set; }
        public List<string> ParentChecklists { get; set; }

        [ExcelHeader("Classification Checklist", 280)]
        public string ParentChecklistExtend
        {
            get
            {
                if (ParentChecklists == null)
                    return string.Empty;

                return string.Join(";" + Environment.NewLine, ParentChecklists);
            }
        }

        [ExcelHeader("Classification Sub-Checklist", 280)]
        public string ClassificationChecklistsExtend
        {
            get
            {
                if (Checklists == null)
                    return string.Empty;

                return string.Join(";" + Environment.NewLine, Checklists);
            }
        }

        [ExcelHeader("Action Item Id", 290)]
        public string ActionItemId { get; set; }

        [ExcelHeader("Action Item Description", 300)]
        public string ActionItemDescription { get; set; }

        [ExcelHeader("Action Item Status", 310)]
        public string ActionItemStatus { get; set; }
        [ExcelHeader("Action Item Priority", 315)]
        public string ActionItemPriority { get; set; }

        [ExcelHeader("Action Item Due Date", 320)]
        public string ActionItemDueDate { get; set; }

        [ExcelHeader("Action Party", 330)]
        public string ActionItemParty { get; set; }

        [ExcelHeader("Action Verifier", 340)]
        public string ActionItemVerifier { get; set; }

        [ExcelHeader("Reporting Channel", 340)]
        public string ReportingChannel { get; set; }
    }
}
