using Newtonsoft.Json;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Model.Entities;
using System;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Services.Impl
{
    public class LogRequestService : ILogRequestService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        private readonly IApplicationSignInManager _signInManager;
        public LogRequestService(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager)
        {
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
        }

        public async Task Log(object request, Exception ex = null)
        {
            try
            {
                var currentRequest = HttpContext.Current.Request;
                var logRequest = new LogRequest()
                {
                    Url = currentRequest.Url.ToString(),
                    Data = JsonConvert.SerializeObject(request),
                    Requester = _signInManager.CurrentUserName,
                    ErrorMessage = ex != null ? StringFormatHelper.GetErrorMessage(ex) : string.Empty,
                    HttpMethod = currentRequest.HttpMethod,
                    Exception = ex != null ? ex.StackTrace : string.Empty
                };
                _unitOfWork.LogRequestRepository.Add(logRequest);
                await _unitOfWork.SaveChangesAsync();
            }
            catch
            {
                // ignored
            }
        }
    }
}
