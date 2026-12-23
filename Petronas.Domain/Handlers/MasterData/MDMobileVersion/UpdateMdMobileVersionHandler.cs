using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDMobileVersion;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDMobileVersion
{
    public class UpdateMdMobileVersionHandler : BaseHandler, ICommandHandler<UpdateMobileVersionCommand, bool>
    {
        #region Methods
        private readonly IApplicationSignInManager _signInManager;

        public UpdateMdMobileVersionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;

        }

        #endregion

        #region Methods

        public bool Execute(UpdateMobileVersionCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UpdateMobileVersionCommand request)
        {
            var mobileVersion = await unitOfWork.MDMobileVersionRepository.GetByIdAsync(request.Id);

            if (mobileVersion != null)
            {
                if (request.Version != null || request.Type != null)
                {
                    mobileVersion.Version = request.Version != null ? request.Version : mobileVersion.Version;
                    mobileVersion.Type = request.Type != null ? request.Type : mobileVersion.Type;
                }
                else
                {
                    if (mobileVersion.Type.Equals(Constant.TypeMobile.Major))
                    {
                        Version currentVersion = new Version(mobileVersion.Version ?? "1.0.0");
                        mobileVersion.Version = new Version(currentVersion.Major + 1,
                            currentVersion.Minor, currentVersion.Build).ToString();
                    }
                    else if (mobileVersion.Type.Equals(Constant.TypeMobile.Minor))
                    {
                        Version currentVersion = new Version(mobileVersion.Version ?? "1.0.0");
                        mobileVersion.Version = new Version(currentVersion.Major,
                            currentVersion.Minor + 1, currentVersion.Build).ToString();
                    }
                    else
                    {
                        Version currentVersion = new Version(mobileVersion.Version ?? "1.0.0");
                        mobileVersion.Version = new Version(currentVersion.Major,
                            currentVersion.Minor, currentVersion.Build + 1).ToString();
                    }

                }

                unitOfWork.MDMobileVersionRepository.Update(mobileVersion);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion
    }
}