using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetIssuesInSafeObservationHandler : BaseInsightDashboardHandler, ICommandHandler<GetIssuesInSafeObservationCommand, IssuesInSafeObservationViewModel>
    {
        public GetIssuesInSafeObservationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<IssuesInSafeObservationViewModel> ExecuteAsync(GetIssuesInSafeObservationCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(x => x.AnalyticSafe != null)
               .Select(d => new UAUCInsightDto()
               {
                   ReportId = d.Id,
                   Status = d.Status,
                   ObservationDateTime = d.ObservationDateTime,
                   AnalyticSafe = d.AnalyticSafe,

                   IsHideForUAUC = d.Location.IsHideForUAUC,
                   IsWFH = d.IsWFH,
                   IsStaff = d.IsStaff,
                   LocationId = d.LocationId,
                   OpuId = d.MDEnterpriseId,
                   BuId = d.BuId,
                   LocationPdtId = d.LocationPdtId,
                   OpuPdtId = d.MDEnterprisePdtId,
                   BuPdtId = d.BuPdtId,

                   CompanyOid = d.CompanyOid,
                   SponsoringDepartmentId = d.SponsoringDepartmentId,
                   SubDepartmentId = d.SubDepartmentId,
                   AiscObservationSource = d.AiscObservationSource,
               });

            query = this.ApplyFilter(query, request);
            var data = query.ToList();
            var grpItems = CookData(data, request.Top);
            var result = new IssuesInSafeObservationViewModel
            {
                Items = grpItems
            };

            #region Fake Data
            //var result = new IssuesInSafeObservationViewModel()
            //{
            //    Items = new List<IssuesInSafeObservationModel>()
            //    {
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Work using proper body harness",
            //            Value = 120
            //        },
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Area properly barricade",
            //            Value = 100
            //        },
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Holding handrail while using stairs",
            //            Value = 80
            //        },
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Wearing seat-belt while driving",
            //            Value = 60
            //        },
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Driving within speed limit",
            //            Value = 40
            //        },
            //        new IssuesInSafeObservationModel()
            //        {
            //            Id = Guid.NewGuid(),
            //            Name = "The generated Lorem Ipsum is therefore always",
            //            Value = 32
            //        },
            //    }
            //};
            #endregion

            return result;
        }

        private List<IssuesInSafeObservationModel> CookData(List<UAUCInsightDto> data, int top)
        {
            var cookDatas = new List<AnalyticSafeWithReportId>();
            foreach (var item in data)
            {
                var actList = new List<string>
                {
                    item.AnalyticSafe.Act1,
                    item.AnalyticSafe.Act2,
                    item.AnalyticSafe.Act3,
                    item.AnalyticSafe.Act4,
                    item.AnalyticSafe.Act5,
                    item.AnalyticSafe.Act6,
                    item.AnalyticSafe.Act7,
                    item.AnalyticSafe.Act8,
                    item.AnalyticSafe.Act9,
                    item.AnalyticSafe.Act10,
                };

                foreach (var act in actList)
                {
                    if (CheckValidAct(act))
                        cookDatas.Add(new AnalyticSafeWithReportId
                        {
                            ReportId = item.ReportId,
                            Act = act
                        });
                }
            }

            var result = cookDatas.GroupBy(x => x.Act)
                .Select(gr => new IssuesInSafeObservationModel
                {
                    Name = gr.Key,
                    Value = gr.Count()
                })
                .OrderByDescending(gr => gr.Value)
                .Take(top)
                .ToList();

            return result;
        }


        private bool CheckValidAct(string act)
        {
            return !string.IsNullOrEmpty(act) && act != "[]" && act != "nan";
        }

        private class AnalyticSafeWithReportId
        {
            public Guid ReportId { get; set; }
            public string Act { get; set; }
        }
    }
}
