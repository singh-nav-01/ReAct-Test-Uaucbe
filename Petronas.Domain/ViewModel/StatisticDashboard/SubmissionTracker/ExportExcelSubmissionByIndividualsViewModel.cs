using DocumentFormat.OpenXml.Bibliography;
using Petronas.Core.Helpers.CustomAttributes;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class ExportExcelSubmissionByIndividualsViewModel : FileDownloadViewModel
    {
    }

    public class SubmissionByClassificationModel
    {
        [ExcelHeader("Reporter/Observer Name", 10)]
        public string Reporter { get; set; }

        [ExcelHeader("Email Address Reporter", 22)]
        public string ReporterEmail { get; set; }

        [ExcelHeader("Company", 150)]
        public string OracleCompanyName { get; set; }

        [ExcelHeader("Department", 150)]
        public string DepartmentName { get; set; }

        //[ExcelHeader("Company/Department", 30)]
        //public string DepartmentExtend
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(OracleCompanyName))
        //            return OracleCompanyName;

        //        if (!string.IsNullOrEmpty(DepartmentName))
        //            return DepartmentName;

        //        return string.Empty;
        //    }
        //}

        [ExcelHeader("Sub-Department/Section", 40)]
        public string SubDepartmentName { get; set; }

        [ExcelHeader("Unsafe Act", 50)]
        public int TotalUnsafeAct { get; set; }

        [ExcelHeader("Unsafe Condition ", 60)]
        public int TotalUnsafeCondition { get; set; }

        [ExcelHeader("Safe Act", 70)]
        public int TotalSafeAct { get; set; }

        [ExcelHeader("Remote Work (Work From Home)", 80)]
        public int TotalWorkFromHome { get; set; }

        [ExcelHeader("Total", 90)]
        public int Total { get; set; }

        [ExcelHeader("Reporting Channel", 340)]
        public string ReportingChannel { get; set; }
    }

    public class OveralSubmissionByClassificationModel : SubmissionByClassificationModel
    {
        [ExcelHeader("Status", 10)]
        public string Status { get; set; }
    }

    public class OveralSubmissionModel
    {
        [ExcelHeader("Reporter/Observer Name", 10)]
        public string Reporter { get; set; }

        [ExcelHeader("Email Address Reporter", 20)]
        public string ReporterEmail { get; set; }

        [ExcelHeader("Company", 30)]
        public string OracleCompanyName { get; set; }

        [ExcelHeader("Department", 30)]
        public string DepartmentName { get; set; }

        //[ExcelHeader("Company/Department", 30)]
        //public string DepartmentExtend
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(OracleCompanyName))
        //            return OracleCompanyName;

        //        if (!string.IsNullOrEmpty(DepartmentName))
        //            return DepartmentName;

        //        return string.Empty;
        //    }
        //}

        [ExcelHeader("Sub-Department/Section", 40)]
        public string SubDepartmentName { get; set; }

        [ExcelHeader("Status", 50)]
        public string Status { get; set; }

        [ExcelHeader("Unsafe Act", 60)]
        public int TotalUnsafeAct { get; set; }

        [ExcelHeader("Unsafe Condition ", 70)]
        public int TotalUnsafeCondition { get; set; }

        [ExcelHeader("Safe Act", 80)]
        public int TotalSafeAct { get; set; }

        [ExcelHeader("Remote Work (Work From Home)", 90)]
        public int TotalWorkFromHome { get; set; }

        [ExcelHeader("Total", 100)]
        public int Total { get; set; }

        [ExcelHeader("Reporting Channel", 340)]
        public string ReportingChannel { get; set; }
    }


    public class SubmissionByReferenceNoModel
    {
        [ExcelHeader("Reporter/Observer Name", 10)]
        public string Reporter { get; set; }

        [ExcelHeader("Email Address Reporter", 20)]
        public string ReporterEmail { get; set; }


        [ExcelHeader("Company", 30)]
        public string OracleCompanyName { get; set; }

        [ExcelHeader("Department", 30)]
        public string DepartmentName { get; set; }

        //[ExcelHeader("Company/Department", 30)]
        //public string DepartmentExtend
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(OracleCompanyName))
        //            return OracleCompanyName;

        //        if (!string.IsNullOrEmpty(DepartmentName))
        //            return DepartmentName;

        //        return string.Empty;
        //    }
        //}

        [ExcelHeader("Sub-Department/Section", 40)]
        public string SubDepartmentName { get; set; }

        [ExcelHeader("Reference No.", 50)]
        public string ReferenceNo { get; set; }

        [ExcelHeader("Observation", 60)]
        public string Observation { get; set; }

        [ExcelHeader("Correction/Immediate Action", 70)]
        public string CorrectionImmediateAction { get; set; }

        [ExcelHeader("Classification", 80)]
        public string Classification { get; set; }

        [ExcelHeader("Observation Date", 90)]
        public string ObservationDate { get; set; }

        [ExcelHeader("Report Status", 100)]
        public string ReportStatus { get; set; }

        [ExcelHeader("Reporting Channel", 340)]
        public string ReportingChannel { get; set; }
    }
}
