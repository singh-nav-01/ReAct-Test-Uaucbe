using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.LatestTimestamp;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.LatestTimestamp
{
    public class GetLatestTimestampHandler : BaseHandler, ICommandHandler<LatestTimestampCommand, LatestTimestampViewModel>
    {
        public GetLatestTimestampHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }
        public LatestTimestampViewModel Execute(LatestTimestampCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<LatestTimestampViewModel> ExecuteAsync(LatestTimestampCommand request)
        {
            var findingCategoryLatest = await unitOfWork.FindingRepository.GetQuery()
                .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var checkListLatest = await unitOfWork.MDCheckListRepository.GetQuery()
                .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var rootCauseLatest = await unitOfWork.RootCauseRepository.GetQuery()
               .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var priorityLatest = await unitOfWork.PriorityRepository.GetQuery()
               .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var roleGroupPropertyUserMappingLatest = await unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var roleAccessRightMappingLatest = await unitOfWork.RoleAccessRightMappingRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var roleGroupPropertyLatest = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var locationTypeLatest = await unitOfWork.MDLocationTypeRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var locationLatest = await unitOfWork.MDLocationRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var enterpriseUserMappingLatest = await unitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var enterpriseLatest = await unitOfWork.MDEnterpriseRepository.GetQuery()
              .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var accessRightLatest = await unitOfWork.MDAccessRightRepository.GetQuery()
             .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var emailTemplateLatest = await unitOfWork.EmailTemplateRepository.GetQuery()
             .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var userLatest = await unitOfWork.UserRepository.GetQuery()
             .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var roleLatest = await unitOfWork.RoleRepository.GetQuery()
             .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var credentialSourceLatest = await unitOfWork.CredentialSourceRepository.GetQuery()
             .OrderByDescending(a => a.UpdatedAt).Select(b => b.UpdatedAt).FirstOrDefaultAsync();

            var LatestDates = new List<DateTime> { findingCategoryLatest, checkListLatest, rootCauseLatest, priorityLatest, roleGroupPropertyUserMappingLatest, roleAccessRightMappingLatest,
                roleGroupPropertyLatest, locationTypeLatest, locationLatest, enterpriseUserMappingLatest, enterpriseLatest, accessRightLatest, emailTemplateLatest,
                userLatest, roleLatest };

            List<DateTime> dates = new List<DateTime>();
            foreach (var item in LatestDates)
            {
                if (item != null)
                {
                    dates.Add(item);
                }

            }

            DateTime max = dates.First();
            foreach (DateTime date in dates)
            {
                if (DateTime.Compare(date, max) == 1)
                    max = date;
            }
            LatestTimestampMasterDataViewModel masterData = new LatestTimestampMasterDataViewModel
            {
                FindingCategoryTimestamp = findingCategoryLatest,
                CheckListTimestamp = checkListLatest,
                RootCauseTimestamp = rootCauseLatest,
                PriorityTimestamp = priorityLatest,
                RoleGroupPropertyUserMappingTimestamp = roleAccessRightMappingLatest,
                RoleAccessRightMappingTimestamp = roleAccessRightMappingLatest,
                RoleGroupPropertyTimestamp = roleGroupPropertyLatest,
                LocationTypeTimestamp = locationTypeLatest,
                LocationTimestamp = locationLatest,
                EnterpriseUserMappingTimestamp = enterpriseUserMappingLatest,
                EnterpriseTimestamp = enterpriseLatest,
                AccessRightTimestamp = accessRightLatest,
                EmailTemplateTimestamp = emailTemplateLatest,
                UserTimestamp = userLatest,
                RoleTimestamp = roleLatest,
                CredentialSourceTimestamp = credentialSourceLatest
            };
            LatestTimestampViewModel result = new LatestTimestampViewModel
            {
                LastUpdatedTimestamp = max,
                ListLatestTimestampMasterData = masterData
            };
            return result;
        }
    }
}
