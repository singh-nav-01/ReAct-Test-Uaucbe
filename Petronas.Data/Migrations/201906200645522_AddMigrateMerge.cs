namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddMigrateMerge : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.MDSWACategory",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            Name = c.String(nullable: false, maxLength: 100),
            //            Description = c.String(),
            //            Type = c.String(),
            //            IsActive = c.Boolean(nullable: false),
            //            MDEnterpriseId = c.Guid(nullable: false),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_MDSWACategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //AddColumn("dbo.UAUCReport", "MDSWACategoryId", c => c.Guid());
            //AddColumn("dbo.UAUCReport", "IsSyncFromUhse", c => c.Boolean());
            //AlterColumn("dbo.AspNetUsers", "Pin", c => c.String(maxLength: 10));
        }

        public override void Down()
        {
            //DropForeignKey("dbo.MDSWACategory", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.MDSWACategory", "InsertedById", "dbo.AspNetUsers");
            //DropIndex("dbo.MDSWACategory", new[] { "UpdatedById" });
            //DropIndex("dbo.MDSWACategory", new[] { "InsertedById" });
            //DropIndex("dbo.MDSWACategory", new[] { "IsDeleted" });
            //AlterColumn("dbo.AspNetUsers", "Pin", c => c.Int());
            //DropColumn("dbo.UAUCReport", "IsSyncFromUhse");
            //DropColumn("dbo.UAUCReport", "MDSWACategoryId");
            //DropTable("dbo.MDSWACategory",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_MDSWACategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
    }
}
