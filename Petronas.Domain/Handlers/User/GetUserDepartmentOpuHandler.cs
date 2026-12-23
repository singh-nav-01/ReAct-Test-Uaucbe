using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.User;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetUserDepartmentOpuHandler : BaseHandler, ICommandHandler<GetUserDepartmentOpuCommand, Guid?>
    {
        public GetUserDepartmentOpuHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<Guid?> ExecuteAsync(GetUserDepartmentOpuCommand request)
        {

            if (request.UserId.HasValue 
                    && (request.UserId.Value != Guid.Empty 
                            || (!string.IsNullOrEmpty(request.UserName)  && request.UserName.ToLower().Contains("systemadmin"))))
            {
                var result = unitOfWork.UserDepartmentMappingRepository.GetQuery()
                                                                        .Where(x => x.UserId == request.UserId && x.EnterpriseId == request.EnterpriseId)
                                                                        .Select(x => x.DepartmentId)
                                                                        .FirstOrDefault();
                return result;
            }

            if (!string.IsNullOrEmpty(request.Email))
            {
                var emailWithMy = request.Email.Contains(".my") ? request.Email : request.Email + ".my";
                var result = unitOfWork.UserRepository.GetQuery().Where(x => x.Email == request.Email || x.Email == emailWithMy)
                                .Join(unitOfWork.UserDepartmentMappingRepository.GetQuery().Where(x => x.EnterpriseId == request.EnterpriseId)
                                    , usr => usr.Id, map => map.UserId, (usr, map) => map.DepartmentId)
                                .FirstOrDefault();
                return result;
            }

            return null;
        }
    }
}
