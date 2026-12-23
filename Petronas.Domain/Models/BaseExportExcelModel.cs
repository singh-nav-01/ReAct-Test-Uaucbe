using Petronas.Core.Common;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Models
{
    public class BaseExportExcelModel : IExportExcelTabSet
    {
        public BaseExportExcelModel()
        {
            //OtherObservers = new List<OtherObserverInforModel>();
        }

        public UAUCReport Report { get; set; }

        public Guid Id { get; set; }

        [ExcelHeader("Reference No.", 10)]
        public string ReferenceNo { get; set; }

        [ExcelHeader("Observation", 20)]
        public string Observation { get; set; }

        [ExcelHeader("Observation Type", 30)]
        public string ObservationType { get; set; }

        [ExcelHeader("Classification", 40)]
        public string Classification
        {
            get
            {
                if (!string.IsNullOrEmpty(ParentChecklistNames))
                {
                    var lstParentChecklistName = ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
                    return string.Join(", ", lstParentChecklistName);
                }

                return null;
            }
        }

        [ExcelHeader("Description", 50)]
        public string Description { get; set; }

        [ExcelHeader("Stop Work", 60)]
        public bool? StopWork { get; set; }

        [ExcelHeader("SWA Level", 70)]
        public string SWALevel { get; set; }

        [ExcelHeader("SWA Category", 80)]
        public string SWACategory { get; set; }

        [ExcelHeader("SWA Permit No", 90)]
        public string SWAPermitNo { get; set; }

        [ExcelHeader("Reporter/Observer Name", 100)]
        public string ObserverName
        {
            get
            {
                if (Observer != null)
                {
                    return Observer.Name;
                }

                return string.Empty;
            }
        }

        #region removed column
        //[ExcelHeader("Email Address Reporter")]
        //public string ReporterEmail
        //{
        //    get
        //    {
        //        if (Observer != null)
        //        {
        //            return Observer.Email;
        //        }

        //        return string.Empty;
        //    }
        //}


        //[ExcelHeader("Other Observer #1 (Registered User - Yes/No)")]
        //public bool? IsRegistedOtherObserver1
        //{
        //    get
        //    {
        //        var firstObserver = OtherObservers.FirstOrDefault();
        //        if (firstObserver != null)
        //            return firstObserver.IsRegisterUser;

        //        return null;
        //    }
        //}

        //[ExcelHeader("Other Observer #1 (Other Observer Name)")]
        //public string OtherObserver1Name
        //{
        //    get
        //    {
        //        var firstObserver = OtherObservers.FirstOrDefault();
        //        if (firstObserver != null)
        //            return firstObserver.Name;

        //        return null;
        //    }
        //}

        //[ExcelHeader("Other Observer #2 (Registered User - Yes/No)")]
        //public bool? IsRegistedOtherObserver2
        //{
        //    get
        //    {
        //        if (OtherObservers.Count() >= 2)
        //        {
        //            var lastObserver = OtherObservers.LastOrDefault();
        //            if (lastObserver != null)
        //                return lastObserver.IsRegisterUser;
        //        }

        //        return null;
        //    }
        //}

        //[ExcelHeader("Other Observer #2 (Other Observer Name)")]
        //public string OtherObserver2Name
        //{
        //    get
        //    {
        //        if (OtherObservers.Count() >= 2)
        //        {
        //            var lastObserver = OtherObservers.LastOrDefault();
        //            if (lastObserver != null)
        //                return lastObserver.Name;
        //        }

        //        return null;
        //    }
        //}
        #endregion

        [ExcelHeader("Company", 110)]
        public string Company { get; set; }

        public string OracleCompanyName { get; set; }

        [ExcelHeader("Department", 120)]
        public string Department { get; set; }

        //[ExcelHeader("Company/Department", 120)]
        //public string DepartmentExtend
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(OracleCompanyName))
        //            return OracleCompanyName;

        //        if (!string.IsNullOrEmpty(Department))
        //            return Department;

        //        return string.Empty;
        //    }
        //}

        #region Observation Date Time
        public DateTime? ObservationDateTime { get; set; }
        [ExcelHeader("Observation Date", 130)]
        public string ObservationDate
        {
            get
            {
                return ObservationDateTime.HasValue ? ObservationDateTime.Value.Date.ToString("M/dd/yyyy") : string.Empty;
            }
        }

        [ExcelHeader("Observation Time", 140)]
        public string ObservationTime
        {
            get
            {
                return ObservationDateTime.HasValue ? ObservationDateTime.Value.Date.ToString("h:mm:ss tt") : string.Empty;
            }
        }
        #endregion

        public DateTime? SubmissionDateTime { get; set; }
        [ExcelHeader("Submission Date", 150)]
        public string SubmissionDate
        {
            get
            {
                return SubmissionDateTime.HasValue ? SubmissionDateTime.Value.Date.ToString("M/dd/yyyy") : string.Empty;
            }
        }

        [ExcelHeader("Business Unit", 160)]
        public string BusinessUnit { get; set; }

        [ExcelHeader("OPU", 170)]
        public string Opu { get; set; }

        [ExcelHeader("Parent Location", 180)]
        public string ParentLocation { get; set; }

        [ExcelHeader("Location", 190)]
        public string Location { get; set; }

        [ExcelHeader("Exact Location", 200)]
        public string ExactLocation { get; set; }

        [ExcelHeader("Report Status", 210)]
        public string Status { get; set; }

        [ExcelHeader("Endorser Name", 220)]
        public string EndorserName { get; set; }

        [ExcelHeader("Activity", 230)]
        public string ReportActivity
        {
            get
            {
                if (!string.IsNullOrEmpty(ActivityNames))
                {
                    var lstParentChecklistName = ActivityNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
                    return string.Join(", ", lstParentChecklistName);
                }

                return null;
            }
        }

        public string ActivityNames { get; set; }

        //[ExcelHeader("Rejected By")]
        //public string RejectedBy { get; set; }

        #region REJECTED DATE TIME
        public DateTime? RejectedDateTime { get; set; }

        [ExcelHeader("Rejected Date", 240)]
        public string RejectedDate
        {
            get
            {
                return RejectedDateTime.HasValue ? RejectedDateTime.Value.Date.ToString("M/dd/yyyy") : string.Empty;
            }
        }
        #endregion

        [ExcelHeader("Reason for Rejection", 250)]
        public string ReasonForRejection { get; set; }

        [ExcelHeader("Is Near Repeats?", 260)]
        public bool IsNearRepeats
        {
            get
            {
                return AnalyticDuplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat;
            }
        }

        [ExcelHeader("Is Duplicate?", 270)]
        public bool IsDuplicate
        {
            get
            {
                return AnalyticDuplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate;
            }
        }

        private string _TrendingInSafeObservation;
        [ExcelHeader("Trending in Safe Observation", 280)]
        public string TrendingInSafeObservation
        {
            get
            {
                if (_TrendingInSafeObservation == null)
                {
                    var list = new List<string>();
                    try
                    {
                        if (AnalyticSafe != null)
                        {
                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act1))
                                list.Add(AnalyticSafe.Act1);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act2))
                                list.Add(AnalyticSafe.Act2);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act3))
                                list.Add(AnalyticSafe.Act3);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act4))
                                list.Add(AnalyticSafe.Act4);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act5))
                                list.Add(AnalyticSafe.Act5);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act6))
                                list.Add(AnalyticSafe.Act6);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act7))
                                list.Add(AnalyticSafe.Act7);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act8))
                                list.Add(AnalyticSafe.Act8);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act9))
                                list.Add(AnalyticSafe.Act9);

                            if (ValiadteTrendingInSafeObservation(AnalyticSafe.Act10))
                                list.Add(AnalyticSafe.Act10);
                        }
                    }
                    catch { }

                    _TrendingInSafeObservation = list.Any() ? string.Join(", ", list) : string.Empty;
                }

                return _TrendingInSafeObservation;
            }
        }

        [ExcelHeader("Is Near Miss?", 290)]
        public bool? IsNearMissAnalytic { get; set; }

        public bool? IsNearMiss { get; set; }

        public byte? AnalyticUniquelyRejected { get; set; }

        [ExcelHeader("Uniquely Rejected", 300)]
        public bool UniquelyRejected
        {
            get
            {
                return AnalyticUniquelyRejected == 1;
            }
        }

        [ExcelHeader("Potential ZeTo", 310)]
        public string PotentialZeTo { get; set; }

        [ExcelHeader("Illness/Injuiry", 320)]
        public bool? IllnessInjury { get; set; }

        [ExcelHeader("Fire/Explosion", 330)]
        public bool? FireExplosion { get; set; }

        [ExcelHeader("LOPC", 340)]
        public bool? Lopc { get; set; }

        [ExcelHeader("Action Taken", 350)]
        public string ActionTaken { get; set; }

        public ExportExcelUserInforModel Observer
        {
            get
            {
                if (this.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport)
                    return ObserverInsertedBy;

                if (this.ObserverReporterId != null)
                    return this.ObserverReporterId;

                return ObserverReporter;
            }
        }

        #region Using for get value of GET PROPERTIES
        public string TypeOfSubmission { get; set; }
        public ExportExcelUserInforModel ObserverInsertedBy { get; set; }
        public ExportExcelUserInforModel ObserverReporterId { get; set; }
        public ExportExcelUserInforModel ObserverReporter { get; set; }
        //public ExportExcelUserInforModel Endorser { get; set; } 

        #region Use for GET Propety "TrendingInSafeObservation"
        public UAUCAnalyticSafe AnalyticSafe { get; set; }
        #endregion

        //#region User for GET PROPERTY "Other Observer"
        //public bool HasOtherObservers { get; set; }
        //public IEnumerable<OtherObserverInforModel> OtherObservers { get; set; }
        //#endregion

        public byte? AnalyticDuplicate { get; set; } // 0, 1, 2

        public string ParentChecklistNames { get; set; } //GetHazardCategoryTablesHandler
        #endregion

        #region Using for filter
        public Guid? LocationId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }
        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        public Guid? OpuPdtId { get; set; }
        public Guid? BuPdtId { get; set; }
        #endregion
        #endregion

        #region Private Method
        private bool ValiadteTrendingInSafeObservation(string act)
        {
            return !string.IsNullOrEmpty(act) && act != "nan" && act != "[]";
        }
        #endregion
    }

    public class ExportExcelUserInforModel
    {
        public string Name { get; set; }

        public string Email { get; set; }
    }

    public class OtherObserverInforModel
    {
        public bool IsRegisterUser { get; set; }
        public string Name { get; set; }
    }
}
