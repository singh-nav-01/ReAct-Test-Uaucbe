namespace Petronas.Core.Command
{
    public class CommandErrorMessage
    {
        public string MemberName { get; set; }
        public string Message { get; set; }

        public CommandErrorMessage()
        {
        }

        public CommandErrorMessage(string memeberName, string message)
        {
            this.MemberName = memeberName;
            this.Message = message;
        }

        public CommandErrorMessage(string message)
        {
            this.Message = message;
        }
    }
}