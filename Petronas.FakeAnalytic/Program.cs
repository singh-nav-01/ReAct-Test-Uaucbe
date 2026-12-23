using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System;
using System.Linq;

namespace Petronas.FakeAnalytic
{
    class Program
    {
        static void Main(string[] args)
        {
            var fakeInsertedDate = DateTime.Today.AddDays(-7);
            using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                FakeAnalytic(unitOfWork, fakeInsertedDate);
                FakeAnalyticPreprocessing(unitOfWork, fakeInsertedDate);
                FakeAnalyticSafe(unitOfWork, fakeInsertedDate);
                FakeAnalyticSubcategory(unitOfWork, fakeInsertedDate);
            }

            Console.ReadLine();
        }

        private static void FakeAnalytic(PetronasUnitOfWork unitOfWork, DateTime fakeInsertedDate)
        {
            var fakeReportItems = unitOfWork.UAUCReportRepository.GetQuery(d => d.Analytic == null && d.InsertedAt >= fakeInsertedDate).ToList();
            if (fakeReportItems.Any())
            {
                var fakeItem = unitOfWork.UAUCAnalyticRepository.GetQuery().OrderBy(c => Guid.NewGuid()).Take(1).FirstOrDefault();
                foreach (var reportItem in fakeReportItems)
                {
                    reportItem.Analytic = new UAUCAnalytic();
                    var cloneFakeItem = reportItem.Analytic;
                    cloneFakeItem.SubmittedDate = fakeItem.SubmittedDate;
                    cloneFakeItem.ObservationDateTime = fakeItem.ObservationDateTime;
                    cloneFakeItem.IllnessInjury = fakeItem.IllnessInjury;
                    cloneFakeItem.FireExplosion = fakeItem.FireExplosion;
                    cloneFakeItem.Lopc = fakeItem.Lopc;
                    cloneFakeItem.PotentialZetoId = fakeItem.PotentialZetoId;
                    cloneFakeItem.Rid = fakeItem.Rid;
                    cloneFakeItem.Duplicate = fakeItem.Duplicate;
                    cloneFakeItem.UniquelyRejected = fakeItem.UniquelyRejected;
                    cloneFakeItem.IsNearMiss = fakeItem.IsNearMiss;
                    cloneFakeItem.DescTranslated = fakeItem.DescTranslated;
                    cloneFakeItem.WordCount = fakeItem.WordCount;
                    cloneFakeItem.ElementCount = fakeItem.ElementCount;
                    cloneFakeItem.PoorQuality = fakeItem.PoorQuality;
                    cloneFakeItem.LocationModified = fakeItem.LocationModified;
                    cloneFakeItem.SiteModified = fakeItem.SiteModified;
                    cloneFakeItem.LocLvl3 = fakeItem.LocLvl3;
                    cloneFakeItem.LocLvl4 = fakeItem.LocLvl4;
                    cloneFakeItem.OpuName = fakeItem.OpuName;
                    cloneFakeItem.BussUnit = fakeItem.BussUnit;
                }
                var numberResult = unitOfWork.SaveChanges();
                Console.WriteLine("numberResult = " + numberResult);
            }
        }

        private static void FakeAnalyticPreprocessing(PetronasUnitOfWork unitOfWork, DateTime fakeInsertedDate)
        {
            var fakeReportItems = unitOfWork.UAUCReportRepository.GetQuery(d => d.AnalyticPreprocessing == null && d.InsertedAt >= fakeInsertedDate).ToList();
            if (fakeReportItems.Any())
            {
                var fakeItem = unitOfWork.UAUCAnalyticPreprocessingRepository.GetQuery().OrderBy(c => Guid.NewGuid()).Take(1).FirstOrDefault();
                foreach (var reportItem in fakeReportItems)
                {
                    reportItem.AnalyticPreprocessing = new UAUCAnalyticPreprocessing();
                    var cloneFakeItem = reportItem.AnalyticPreprocessing;
                    cloneFakeItem.People = fakeItem.People;
                    cloneFakeItem.Entity = fakeItem.Entity;
                    cloneFakeItem.Issue = fakeItem.Issue;
                    cloneFakeItem.SpecLocation = fakeItem.SpecLocation;
                    cloneFakeItem.Activity = fakeItem.Activity;
                    cloneFakeItem.IsUpstream = fakeItem.IsUpstream;
                }
                var numberResult = unitOfWork.SaveChanges();
                Console.WriteLine("numberResult = " + numberResult);
            }
        }

        private static void FakeAnalyticSafe(PetronasUnitOfWork unitOfWork, DateTime fakeInsertedDate)
        {
            var fakeReportItems = unitOfWork.UAUCReportRepository.GetQuery(d => d.AnalyticSafe == null && d.InsertedAt >= fakeInsertedDate).ToList();
            if (fakeReportItems.Any())
            {
                var fakeItem = unitOfWork.UAUCAnalyticSafeRepository.GetQuery().OrderBy(c => Guid.NewGuid()).Take(1).FirstOrDefault();
                foreach (var reportItem in fakeReportItems)
                {
                    reportItem.AnalyticSafe = new UAUCAnalyticSafe();
                    var cloneFakeItem = reportItem.AnalyticSafe;
                    cloneFakeItem.Act1 = fakeItem.Act1;
                    cloneFakeItem.Act2 = fakeItem.Act2;
                    cloneFakeItem.Act3 = fakeItem.Act3;
                    cloneFakeItem.Act4 = fakeItem.Act4;
                    cloneFakeItem.Act5 = fakeItem.Act5;
                    cloneFakeItem.Act6 = fakeItem.Act6;
                    cloneFakeItem.Act7 = fakeItem.Act7;
                    cloneFakeItem.Act8 = fakeItem.Act8;
                    cloneFakeItem.Act9 = fakeItem.Act9;
                    cloneFakeItem.Act10 = fakeItem.Act10;
                }
                var numberResult = unitOfWork.SaveChanges();
                Console.WriteLine("numberResult = " + numberResult);
            }
        }

        private static void FakeAnalyticSubcategory(PetronasUnitOfWork unitOfWork, DateTime fakeInsertedDate)
        {
            var fakeReportItems = unitOfWork.UAUCReportRepository.GetQuery(d => d.UAUCAnalyticSubcategory == null && d.InsertedAt >= fakeInsertedDate).ToList();
            if (fakeReportItems.Any())
            {
                var fakeItem = unitOfWork.UAUCAnalyticSubcategoryRepository.GetQuery().OrderBy(c => Guid.NewGuid()).Take(1).FirstOrDefault();
                foreach (var reportItem in fakeReportItems)
                {
                    reportItem.UAUCAnalyticSubcategory = new UAUCAnalyticSubcategory();
                    var cloneFakeItem = reportItem.UAUCAnalyticSubcategory;
                    cloneFakeItem.LopcCategory = fakeItem.LopcCategory;
                    cloneFakeItem.FireCategory = fakeItem.FireCategory;
                    cloneFakeItem.FireCauses = fakeItem.FireCauses;
                    cloneFakeItem.LopcSubcategories = fakeItem.LopcSubcategories;
                }
                var numberResult = unitOfWork.SaveChanges();
                Console.WriteLine("numberResult = " + numberResult);
            }
        }
    }
}
