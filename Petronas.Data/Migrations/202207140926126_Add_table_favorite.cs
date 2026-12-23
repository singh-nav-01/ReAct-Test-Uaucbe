namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_table_favorite : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Favorite",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UserId = c.Guid(),
                    FavoriteId = c.Guid(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Favorite_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UserId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.Favorite", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Favorite", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Favorite", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.Favorite", new[] { "UpdatedById" });
            DropIndex("dbo.Favorite", new[] { "InsertedById" });
            DropIndex("dbo.Favorite", new[] { "IsDeleted" });
            DropIndex("dbo.Favorite", new[] { "UserId" });
            DropTable("dbo.Favorite",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Favorite_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
