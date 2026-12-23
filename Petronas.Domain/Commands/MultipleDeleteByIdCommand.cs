namespace Petronas.Domain.Commands
{
    public class MultipleDeleteByIdCommand
    {
        public MultipleDeleteByIdCommand(string[] ids)
        {
            Ids = ids;
        }

        public string[] Ids { get; set; }
    }
}