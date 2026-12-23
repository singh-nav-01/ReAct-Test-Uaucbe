namespace Petronas.Data.RequestModel
{
    public class AuthenticationRequest
    {
        public string UserName { get; set; }

        public string Password { get; set; }

        public string Domain { get; set; }

        public bool IsPetroweb { get; set; }
    }
}
