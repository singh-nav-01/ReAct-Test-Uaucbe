namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnMDSWACategoryIdfortableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "MDSWACategoryId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "MDSWACategoryId");
        }
    }
}
