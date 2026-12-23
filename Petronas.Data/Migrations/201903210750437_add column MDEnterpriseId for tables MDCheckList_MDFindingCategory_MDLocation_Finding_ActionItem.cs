namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class addcolumnMDEnterpriseIdfortablesMDCheckList_MDFindingCategory_MDLocation_Finding_ActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "MDEnterpriseId", c => c.Guid(nullable: false));
            AddColumn("dbo.Finding", "MDEnterpriseId", c => c.Guid(nullable: false));
            //AddColumn("dbo.MDChecklist", "MDEnterpriseId", c => c.Guid(nullable: false));
            AddColumn("dbo.MDLocationType", "MDEnterpriseId", c => c.Guid(nullable: false));
            AddColumn("dbo.MDFindingCategory", "MDEnterpriseId", c => c.Guid(nullable: false));
            AddColumn("dbo.Priority", "MDEnterpriseId", c => c.Guid(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Priority", "MDEnterpriseId");
            DropColumn("dbo.MDFindingCategory", "MDEnterpriseId");
            DropColumn("dbo.MDLocationType", "MDEnterpriseId");
            DropColumn("dbo.MDChecklist", "MDEnterpriseId");
            DropColumn("dbo.Finding", "MDEnterpriseId");
            DropColumn("dbo.ActionItem", "MDEnterpriseId");
        }
    }
}
