namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_FK_ResumptionAuthorityId_ApplicationUser : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "ResumptionAuthorityId");
            AddForeignKey("dbo.UAUCReport", "ResumptionAuthorityId", "dbo.AspNetUsers", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "ResumptionAuthorityId", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReport", new[] { "ResumptionAuthorityId" });
        }
    }
}
