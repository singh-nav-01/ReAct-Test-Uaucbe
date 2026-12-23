namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeRid2BigInt : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.UAUCAnalytic", "Rid", c => c.Long());
            AlterColumn("dbo.UAUCAnalyticRid", "Rid", c => c.Long());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCAnalyticRid", "Rid", c => c.Byte());
            AlterColumn("dbo.UAUCAnalytic", "Rid", c => c.Byte());
        }
    }
}
