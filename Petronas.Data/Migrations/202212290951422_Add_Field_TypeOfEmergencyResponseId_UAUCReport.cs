namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Field_TypeOfEmergencyResponseId_UAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "TypeOfEmergencyResponseId", c => c.Guid());
            CreateIndex("dbo.UAUCReport", "TypeOfEmergencyResponseId");
            AddForeignKey("dbo.UAUCReport", "TypeOfEmergencyResponseId", "dbo.MDTypeOfEmergencyResponse", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "TypeOfEmergencyResponseId", "dbo.MDTypeOfEmergencyResponse");
            DropIndex("dbo.UAUCReport", new[] { "TypeOfEmergencyResponseId" });
            DropColumn("dbo.UAUCReport", "TypeOfEmergencyResponseId");
        }
    }
}
