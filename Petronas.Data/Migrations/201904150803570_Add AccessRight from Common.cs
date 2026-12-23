namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddAccessRightfromCommon : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RoleAccessRightMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RoleId = c.Guid(nullable: false),
                    MDAccessRightId = c.Guid(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RoleAccessRightMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDAccessRights", t => t.MDAccessRightId)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.RoleId)
                .Index(t => t.MDAccessRightId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.WorkflowStateCommand", "IsAllowPermissionChecking", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropForeignKey("dbo.RoleAccessRightMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RoleAccessRightMapping", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.RoleAccessRightMapping", "MDAccessRightId", "dbo.MDAccessRights");
            DropForeignKey("dbo.RoleAccessRightMapping", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.RoleAccessRightMapping", new[] { "UpdatedById" });
            DropIndex("dbo.RoleAccessRightMapping", new[] { "InsertedById" });
            DropIndex("dbo.RoleAccessRightMapping", new[] { "IsDeleted" });
            DropIndex("dbo.RoleAccessRightMapping", new[] { "MDAccessRightId" });
            DropIndex("dbo.RoleAccessRightMapping", new[] { "RoleId" });
            DropColumn("dbo.WorkflowStateCommand", "IsAllowPermissionChecking");
            DropTable("dbo.RoleAccessRightMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RoleAccessRightMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
