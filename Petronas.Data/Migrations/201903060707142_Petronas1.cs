namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Petronas1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.MDEnterprise", "SHIELDValue", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.MDEnterprise", "SHIELDValue", c => c.Int());
        }
    }
}
