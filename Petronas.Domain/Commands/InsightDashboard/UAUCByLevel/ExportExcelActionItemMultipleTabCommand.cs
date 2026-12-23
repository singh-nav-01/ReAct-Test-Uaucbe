namespace Petronas.Domain.Commands
{
    public class ExportExcelActionItemMultipleTabCommand : ExportExcelUAUCByLevelMultipleTabCommand
    {
        public int OverdueDateRange { get; set; }
    }
}
