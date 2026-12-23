using System;

namespace Petronas.Core.Model
{
    public class SsoResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public Guid AccessToken { get; set; }
    }
}
