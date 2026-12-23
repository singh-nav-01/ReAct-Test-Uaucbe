namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class addtableusersetting : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserSetting",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Type = c.String(),
                    Name = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserSetting_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UserSetting", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UserSetting", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UserSetting", new[] { "UpdatedById" });
            DropIndex("dbo.UserSetting", new[] { "InsertedById" });
            DropIndex("dbo.UserSetting", new[] { "IsDeleted" });
            DropTable("dbo.UserSetting",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserSetting_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
