using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using Petronas.UAUCFakeData.Extensions;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.UAUCFakeData
{
    public class OpuRandomInfo
    {
        public MDEnterprise OpuItem { get; set; }
        public int NumberItem { get; set; }
    }

    static class Program
    {
        static readonly Random random = new Random();
        static DateTime startDate = new DateTime(2019, 1, 1);
        static DateTime endDate = DateTime.Today;
        static int batchUpdate = Convert.ToInt32(ConfigurationManager.AppSettings["BathUpdate"]);

        static void Main(string[] args)
        {
            using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {

                string buName = "PD&T";
                var buItem = unitOfWork.MDEnterpriseRepository.GetQuery(d => (d.Name == buName || d.AcronymName == buName)
                    && d.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                    .FirstOrDefault();
                if (buItem != null)
                {
                    int numberOfRandomItem = Convert.ToInt32(ConfigurationManager.AppSettings["TotalFakeBU_PDT"]);

                    // Get all OPU of BU
                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => (d.EnterpriseParentId == buItem.Id
                           || d.EnterpriseParent.EnterpriseParentId == buItem.Id
                           || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == buItem.Id)
                       && d.EnterpriseType.Name == Constant.EnterpriseType.OPU)
                        .ToList();

                    if (opuItems.Any())
                    {
                        opuItems = opuItems.RandomSmallList(random);

                        var lstOpuRandomInfo = new System.Collections.Generic.List<OpuRandomInfo>();
                        for (int i = opuItems.Count - 1; i >= 0; i--)
                        {
                            var opuItem = opuItems[i];
                            if (i == 0)
                            {
                                var randomNumber = numberOfRandomItem - lstOpuRandomInfo.Sum(d => d.NumberItem);
                                lstOpuRandomInfo.Add(new OpuRandomInfo()
                                {
                                    OpuItem = opuItem,
                                    NumberItem = randomNumber
                                });
                                Console.WriteLine("OPU: " + opuItem.Name + " ____ RANDOM NUMBER: " + randomNumber);
                                File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "OPU: " + opuItem.Name + " ____ RANDOM NUMBER: " + randomNumber + Environment.NewLine);
                            }
                            else
                            {
                                var randomNumber = random.Next(100, (int)numberOfRandomItem / opuItems.Count);
                                lstOpuRandomInfo.Add(new OpuRandomInfo()
                                {
                                    OpuItem = opuItem,
                                    NumberItem = randomNumber
                                });
                                Console.WriteLine("OPU: " + opuItem.Name + " ____ RANDOM NUMBER: " + randomNumber);
                                File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "OPU: " + opuItem.Name + " ____ RANDOM NUMBER: " + randomNumber + Environment.NewLine);
                            }

                            opuItems.RemoveAt(i);
                        }

                        foreach (var opuItemInfo in lstOpuRandomInfo)
                        {
                            FakeDataForOpu(unitOfWork, opuItemInfo.OpuItem, opuItemInfo.NumberItem);
                        }
                    }
                }


            }

            Console.ReadLine();
        }

        private static void FakeDataForOpu(PetronasUnitOfWork unitOfWork, MDEnterprise opuItem, int numberOfRandomItem)
        {
            var shortOpuName = opuItem.AcronymName != null ? opuItem.AcronymName : opuItem.Name;

            #region Get Leaf Location under OPU
            var parentLocationIds = unitOfWork.MDLocationRepository.GetQuery(d => d.MDEnterpriseId == opuItem.Id && d.LocationParentId != null)
                            .Select(d => d.LocationParentId.Value)
                            .Distinct()
                            .ToList();

            var childLocationIds = unitOfWork.MDLocationRepository.GetQuery(d => d.MDEnterpriseId == opuItem.Id
                && parentLocationIds.Contains(d.LocationParentId.Value))
                .Select(d => d.Id)
                .ToList();

            if (!parentLocationIds.Any() || !childLocationIds.Any())
            {
                var locationTypeRootId = unitOfWork.MDLocationTypeRepository.GetQuery(d => d.Name == Constant.LocationType.Root).Select(d => d.Id).FirstOrDefault();
                var locationTypeDepartmentId = unitOfWork.MDLocationTypeRepository.GetQuery(d => d.Name == Constant.LocationType.Department).Select(d => d.Id).FirstOrDefault();

                // Create a new root Location, then create a child
                var locationItem = new MDLocation()
                {
                    Name = opuItem.Name,
                    LocationTypeId = locationTypeRootId,
                    MDEnterpriseId = opuItem.Id,
                    IsActive = true,
                };

                var childLocationItem = new MDLocation()
                {
                    Name = opuItem.Name + " - Fake Location 001",
                    LocationTypeId = locationTypeDepartmentId,
                    LocationParent = locationItem,
                    MDEnterpriseId = opuItem.Id,
                    IsActive = true,
                };

                unitOfWork.MDLocationRepository.Add(locationItem);
                unitOfWork.MDLocationRepository.Add(childLocationItem);
                unitOfWork.SaveChanges();

                parentLocationIds = unitOfWork.MDLocationRepository.GetQuery(d => d.MDEnterpriseId == opuItem.Id && d.LocationParentId != null)
                    .Select(d => d.LocationParentId.Value)
                    .Distinct()
                    .ToList();

                childLocationIds = unitOfWork.MDLocationRepository.GetQuery(d => d.MDEnterpriseId == opuItem.Id
                    && parentLocationIds.Contains(d.LocationParentId.Value))
                    .Select(d => d.Id)
                    .ToList();
            }
            #endregion

            var locationLeafIds = childLocationIds.Where(d => parentLocationIds.All(p => p != d)).ToList();
            if (locationLeafIds.Any())
            {
                var buId = GetHigherIdByLowerLevelId(unitOfWork, opuItem.Id, Constant.EnterpriseType.BusinessUnit);
                if (buId == null)
                {
                    Console.WriteLine("ERROR: ---------------------------- BU IS NULL ----------------------------");
                    Console.ReadLine();
                    return;
                }

                var lstObservation = unitOfWork.UAUCReportRepository.GetQuery(d => !string.IsNullOrEmpty(d.Observation))
                    .Select(d => d.Observation)
                    .Distinct()
                    .Take(100)
                    .ToList();
                var lstCorrectionImmediateAction = unitOfWork.UAUCReportRepository.GetQuery(d => !string.IsNullOrEmpty(d.CorrectionImmediateAction))
                    .Select(d => d.CorrectionImmediateAction)
                    .Distinct()
                    .Take(100)
                    .ToList();
                var lstUserName = unitOfWork.UserRepository.GetQuery(d => !string.IsNullOrEmpty(d.UserName))
                    .Select(d => d.UserName)
                    .Distinct()
                    .ToList();
                var lstChecklistObj = unitOfWork.MDCheckListRepository.GetQuery(d => d.ParentId != null)
                    .Select(d => new
                    {
                        Id = d.Id,
                        ParentId = d.ParentId
                    })
                    .ToList();
                var analyticZetoIds = unitOfWork.UAUCAnalyticZetoRepository.GetQuery().Select(d => d.Id).ToList();

                var arrHazardClassition = new string[]
                {
                            Constant.UAUC.HazardClassification.UnsafeAct,
                            Constant.UAUC.HazardClassification.UnsafeCondition,
                            Constant.UAUC.HazardClassification.SafeAct
                };
                var arrStatus = new string[]
                {
                            WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                            WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                            WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
                            WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
                            WorkflowStatus.UAUCReportWorkflowStatus.Approved,
                            WorkflowStatus.UAUCReportWorkflowStatus.Reverted,
                            WorkflowStatus.UAUCReportWorkflowStatus.Rejected,
                            WorkflowStatus.UAUCReportWorkflowStatus.Closed,
                };

                for (int i = 1; i <= numberOfRandomItem; i++)
                {
                    var reportItem = new UAUCReport()
                    {
                        Id = Guid.NewGuid()
                    };

                    reportItem.ObservationDateTime = RandomDateOnRange(startDate, endDate);

                    reportItem.ReportNo = string.Format("UAUC/{0}/{1}/{2}",
                        shortOpuName,
                        reportItem.ObservationDateTime.Value.Year,
                        i.ToString().PadLeft(4, '0'));

                    reportItem.LocationId = locationLeafIds[random.Next(locationLeafIds.Count)];
                    reportItem.Observation = lstObservation[random.Next(lstObservation.Count)];
                    reportItem.HazardDescription = "FAKE Hazard Description " + reportItem.ReportNo;
                    reportItem.CorrectionImmediateAction = lstCorrectionImmediateAction[random.Next(lstCorrectionImmediateAction.Count)];
                    reportItem.EndorserUserName = lstUserName[random.Next(lstUserName.Count)];

                    reportItem.StopWork = DateTime.Now.Ticks % 2 == 0;

                    var arrFalseItem = new bool[] { false, false, false };
                    int randomTrueFalseRange = random.Next(0, arrFalseItem.Length); // From 0 => 2
                    arrFalseItem[randomTrueFalseRange] = true;
                    reportItem.IsUnsafeAct = arrFalseItem[0];
                    reportItem.IsUnsafeCondition = arrFalseItem[1];
                    reportItem.IsSafeAct = arrFalseItem[2];
                    reportItem.HazardClassification = arrHazardClassition[randomTrueFalseRange];
                    reportItem.Status = arrStatus[random.Next(arrStatus.Length)];
                    reportItem.MDEnterpriseId = opuItem.Id;
                    reportItem.BuId = buId;

                    // Add UAUCReportChecklist
                    var mdChecklist = lstChecklistObj[random.Next(lstChecklistObj.Count)];
                    var uAUCReportChecklist = new UAUCReportChecklist()
                    {
                        Id = Guid.NewGuid(),
                        UAUCReportId = reportItem.Id,
                        ChecklistId = mdChecklist.Id,
                        ParentChecklistId = mdChecklist.ParentId
                    };

                    // FAKE Analatic
                    var arrFalseItem2 = new bool[] { false, false, false };
                    int randomTrueFalseRange2 = random.Next(0, arrFalseItem2.Length); // From 0 => 2
                    arrFalseItem2[randomTrueFalseRange2] = true;

                    var analyticItem = new UAUCAnalytic()
                    {
                        Id = reportItem.Id,
                        PotentialZetoId = analyticZetoIds[random.Next(analyticZetoIds.Count)],
                        IllnessInjury = arrFalseItem2[0],
                        FireExplosion = arrFalseItem2[1],
                        Lopc = arrFalseItem2[2],
                        Rid = (byte)RandomNumber(),
                        PoorQuality = RandomTrueFalse(),
                    };

                    unitOfWork.DataContext.UAUCReports.Add(reportItem);
                    unitOfWork.DataContext.UAUCReportChecklists.Add(uAUCReportChecklist);
                    unitOfWork.DataContext.UAUCAnalytics.Add(analyticItem);
                    if (i % batchUpdate == 0)
                    {
                        try
                        {
                            int itemsSaved = unitOfWork.BulkSaveChanges();
                            Console.WriteLine("itemsSaved = " + itemsSaved);
                            File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "itemsSaved = " + itemsSaved + Environment.NewLine);
                            File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "Total Count Item Saved = " + i + Environment.NewLine);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ex = " + ex);
                            File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "Ex = " + ex + Environment.NewLine);
                        }
                    }
                }
                try
                {
                    int itemsSaved = unitOfWork.BulkSaveChanges();
                    Console.WriteLine("itemsSaved = " + itemsSaved);
                    File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "itemsSaved = " + itemsSaved + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ex = " + ex);
                    File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "Ex = " + ex + Environment.NewLine);
                }
                Console.WriteLine("FINISH MIGRATION DATA --------------------");
                File.AppendAllText("C:\\Petronas.UAUCFakeData.log", "FINISH MIGRATION DATA --------------------" + Environment.NewLine);
            }
        }

        private static DateTime RandomDateOnRange(DateTime from, DateTime to)
        {
            var range = to - from;
            var randTimeSpan = new TimeSpan((long)(random.NextDouble() * range.Ticks));

            return from + randTimeSpan;
        }

        private static Guid? GetHigherIdByLowerLevelId(IPetronasUnitOfWork unitOfWork, Guid lowerLevelId, string parentType)
        {
            var parentItem = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.Id == lowerLevelId)
                .Select(d => new
                {
                    EnterpriseId = d.EnterpriseParentId,
                    TypeName = d.EnterpriseParent.EnterpriseType.Name
                })
                .FirstOrDefault();

            if (parentItem.EnterpriseId == null)
                return null;

            if (parentItem.TypeName == parentType)
                return parentItem.EnterpriseId;

            return GetHigherIdByLowerLevelId(unitOfWork, parentItem.EnterpriseId.Value, parentType);
        }

        private static bool RandomTrueFalse()
        {
            return DateTime.Now.Millisecond % 2 == 0;
        }

        private static int RandomNumber()
        {
            int min = 1;
            int max = 5;
            Random random = new Random();
            return random.Next(min, max);
        }

    }
}
