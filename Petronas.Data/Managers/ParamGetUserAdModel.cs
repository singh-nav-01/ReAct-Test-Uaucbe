using System.Collections.Generic;

namespace Petronas.Data.Managers
{
    public class ParamGetUserAdModel
    {
        public List<string> Emails { get; set; }
        public string ConnectionString { get; set; }
        public string DomainUserName { get; set; }
        public string DomainPassword { get; set; }

    }
}
