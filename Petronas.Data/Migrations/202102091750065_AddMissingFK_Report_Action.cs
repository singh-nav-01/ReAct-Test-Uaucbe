namespace Petronas.Data.Migrations
{

    public partial class AddMissingFK_Report_Action : DbMigrationBase
    {
        public override void Up()
        {
            CreateIndex("dbo.ActionItem", "ActionPartyId");
            CreateIndex("dbo.ActionItem", "ReassignedActionPartyId");
            CreateIndex("dbo.ActionItem", "ActionVerifierId");
            CreateIndex("dbo.ActionItem", "ReassignmentApproverId");
            CreateIndex("dbo.UAUCReport", "EndorserUserId");
            CreateIndex("dbo.UAUCReport", "ReporterId");
            AddForeignKeyNoCheckConstraint("dbo.ActionItem", "ActionPartyId", "dbo.AspNetUsers", "Id");
            AddForeignKeyNoCheckConstraint("dbo.ActionItem", "ActionVerifierId", "dbo.AspNetUsers", "Id");
            AddForeignKeyNoCheckConstraint("dbo.UAUCReport", "EndorserUserId", "dbo.AspNetUsers", "Id");
            AddForeignKeyNoCheckConstraint("dbo.UAUCReport", "ReporterId", "dbo.AspNetUsers", "Id");
            AddForeignKeyNoCheckConstraint("dbo.ActionItem", "ReassignedActionPartyId", "dbo.AspNetUsers", "Id");
            AddForeignKeyNoCheckConstraint("dbo.ActionItem", "ReassignmentApproverId", "dbo.AspNetUsers", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.ActionItem", "ReassignmentApproverId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "ReassignedActionPartyId", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReport", "ReporterId", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReport", "EndorserUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "ActionVerifierId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "ActionPartyId", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReport", new[] { "ReporterId" });
            DropIndex("dbo.UAUCReport", new[] { "EndorserUserId" });
            DropIndex("dbo.ActionItem", new[] { "ReassignmentApproverId" });
            DropIndex("dbo.ActionItem", new[] { "ActionVerifierId" });
            DropIndex("dbo.ActionItem", new[] { "ReassignedActionPartyId" });
            DropIndex("dbo.ActionItem", new[] { "ActionPartyId" });
        }
    }
}
