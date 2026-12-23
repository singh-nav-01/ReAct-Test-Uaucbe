namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateMigrationDB : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.MDLocation", "MDEnterprisePdtId", c => c.Guid());
            //AddColumn("dbo.UAUCReport", "MDEnterprisePdtId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "MDEnterprisePdtId");
            DropColumn("dbo.MDLocation", "MDEnterprisePdtId");
        }
    }
}
