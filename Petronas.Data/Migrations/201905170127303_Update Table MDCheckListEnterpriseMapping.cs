namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateTableMDCheckListEnterpriseMapping : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDCheckListInterpriseMapping", "Action", c => c.String());
            DropColumn("dbo.MDCheckListInterpriseMapping", "Description");
        }

        public override void Down()
        {
            AddColumn("dbo.MDCheckListInterpriseMapping", "Description", c => c.String(nullable: false));
            DropColumn("dbo.MDCheckListInterpriseMapping", "Action");
        }
    }
}
