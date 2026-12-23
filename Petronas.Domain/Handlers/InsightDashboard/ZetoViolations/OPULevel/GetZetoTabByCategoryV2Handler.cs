using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetZetoTabByCategoryV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetZetoTabByCategoryCommand, List<ZetoTabByCategoryViewModel>>
    {
        public GetZetoTabByCategoryV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<ZetoTabByCategoryViewModel>> ExecuteAsync(GetZetoTabByCategoryCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            // Optimize Zeto query: should get from Analytic table
            var query = unitOfWork.SummaryZetoRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    PotentialZetoId = d.ZetoId,
                    ZetoDescription = d.Zeto.ZetoDescription,
                    IsActiveMisc = d.Zeto.IsActiveMisc,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);

            var result = query.GroupBy(d => new { PotentialZetoId = d.PotentialZetoId.Value, d.ZetoDescription })
                .Select(grp => new ZetoTabByCategoryViewModel()
                {
                    PotentialZetoId = grp.Key.PotentialZetoId,
                    PotentialZetoDescription = grp.Key.ZetoDescription,
                    Count = grp.Sum(d => d.ReportCount)
                })
                .ToList();

            #region Fake Data

            //var result = new List<ZetoTabByCategoryViewModel>()
            //{
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("463D33FE-93A1-4EBE-883A-0EE9689EFC90"),
            //        PotentialZetoDescription = "Work with a valid work permit (PTW) required by the job",
            //        Total = 228,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("5CD5D503-49D2-4D90-B152-16262CB0E640"),
            //        PotentialZetoDescription = "Verify energy isolation before starting work",
            //        Total = 32,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("31504A5B-3651-4341-B21D-17D3FC0ED709"),
            //        PotentialZetoDescription = "Obtain authorisation before overriding or disabling safety critical equipmen",
            //        Total = 12,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("3CC923F4-58B1-457E-82A4-292C40FC0363"),
            //        PotentialZetoDescription = "Obtain authorisation before entering confined space",
            //        Total = 43,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("FC0A0B18-0197-4AFC-A2FB-2C83D8930BEF"),
            //        PotentialZetoDescription = "Protect yourself against a fall when working at height",
            //        Total = 11,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("C2013C14-F388-490D-9D36-42E81B0C7847"),
            //        PotentialZetoDescription = "Use the correct personal protective equipment (PPE) when handling hazardous chemicals",
            //        Total = 35,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("DAF17CD9-0397-4240-8176-43D3A8FF4EC5"),
            //        PotentialZetoDescription = "Obtain authorisation before excavation or entering a trench",
            //        Total = 46,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("96972B2C-76B9-4CAC-ADB6-5245556E6A6A"),
            //        PotentialZetoDescription = "Do not position yourself under a suspended load",
            //        Total = 46,
            //    },
            //    new ZetoTabByCategoryViewModel()
            //    {
            //        PotentialZetoId = new Guid("5BC7F3AE-EC9F-4980-923B-622B955848DC"),
            //        PotentialZetoDescription = "Do not smoke outside designated areas or bring potential ignition sources into process areas without authorisation",
            //        Total = 98,
            //    }
            //};

            #endregion

            return result;
        }
    }
}

