namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddRejectField2Report : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "RejectedById", c => c.Guid());
            AddColumn("dbo.UAUCReport", "RejectedDate", c => c.DateTime());
            AddColumn("dbo.UAUCReport", "ReasonForRejection", c => c.String());
            CreateIndex("dbo.UAUCReport", "RejectedById");
            AddForeignKey("dbo.UAUCReport", "RejectedById", "dbo.AspNetUsers", "Id");

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);
            SqlFile(path + @"\Migrations\Scripts\20200804_Update_Rejected_Data_To_UAUCReport.sql");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "RejectedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReport", new[] { "RejectedById" });
            DropColumn("dbo.UAUCReport", "ReasonForRejection");
            DropColumn("dbo.UAUCReport", "RejectedDate");
            DropColumn("dbo.UAUCReport", "RejectedById");
        }
    }
}
