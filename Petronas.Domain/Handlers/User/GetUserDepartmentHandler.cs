using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.User;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserDepartmentHandler : BaseHandler, ICommandHandler<GetUserDepartmentByEmailCommand, string>
    {
        public GetUserDepartmentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<string> ExecuteAsync(GetUserDepartmentByEmailCommand request)
        {
            var user = unitOfWork.UserRepository.GetQuery().Where(x => x.Email == request.Email).FirstOrDefault();

            if (user != null)
            {
                var userDepartmentId = user.DepartmentId;
                if (userDepartmentId != null)
                {
                    var department = unitOfWork.MDLocationRepository.GetQueryById(userDepartmentId.Value).FirstOrDefault().Name;
                    return department;
                }
            }
            return null;
        }
    }
}
