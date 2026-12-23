namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColor4Location_ChangeTScolor2TrendSpikesType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "ColorCode", c => c.String(maxLength: 16));
            AddColumn("dbo.UAUCAnalyticTS", "TrendSpikesType", c => c.String(maxLength: 16));
            DropColumn("dbo.UAUCAnalyticTS", "ColorCode");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticTS", "ColorCode", c => c.String(maxLength: 16));
            DropColumn("dbo.UAUCAnalyticTS", "TrendSpikesType");
            DropColumn("dbo.MDLocation", "ColorCode");
        }
    }
}
