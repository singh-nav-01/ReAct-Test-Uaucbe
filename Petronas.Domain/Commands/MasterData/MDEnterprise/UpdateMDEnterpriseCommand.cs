namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class UpdateMDEnterpriseCommand : CreateMDEnterpriseCommand
    {
        public bool? IsTenantCare { get; set; }
    }
}
