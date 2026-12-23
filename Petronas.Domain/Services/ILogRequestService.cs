using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface ILogRequestService
    {
        Task Log(object request, Exception ex = null);
    }
}
