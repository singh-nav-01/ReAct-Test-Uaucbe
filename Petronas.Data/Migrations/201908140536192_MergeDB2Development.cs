namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeDB2Development : DbMigration
    {
        public override void Up()
        {
            //DropForeignKey("dbo.Attachments", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.Attachments", "UpdatedById", "dbo.AspNetUsers");
            //DropIndex("dbo.Attachments", new[] { "InsertedById" });
            //DropIndex("dbo.Attachments", new[] { "UpdatedById" });
        }

        public override void Down()
        {
            //CreateIndex("dbo.Attachments", "UpdatedById");
            //CreateIndex("dbo.Attachments", "InsertedById");
            //AddForeignKey("dbo.Attachments", "UpdatedById", "dbo.AspNetUsers", "Id");
            //AddForeignKey("dbo.Attachments", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
