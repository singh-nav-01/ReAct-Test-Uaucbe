namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class adduaucremarkclosure : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "ClosureRemark", c => c.String());
            AddColumn("dbo.UAUCReport", "SubDepartmentId", c => c.Guid());
            CreateIndex("dbo.UAUCReport", "SubDepartmentId");
            AddForeignKey("dbo.UAUCReport", "SubDepartmentId", "dbo.MDLocation", "Id");


            Sql(@"IF NOT EXISTS
(
    SELECT *
    FROM dbo.MDLocationType
    WHERE Name = 'Sub-Department/Section'
)
BEGIN
    INSERT INTO dbo.MDLocationType
    (
        Id,
        Name,
        Description,
        IsActive,
        IsDeleted,
        InsertedById,
        InsertedAt,
        UpdatedById,
        UpdatedAt,
        MDEnterpriseId
    )
    VALUES
    (   NEWID(),                                -- Id - uniqueidentifier
        'Sub-Department/Section',               -- Name - nvarchar(max)
        'Sub-Department/Section',               -- Description - nvarchar(max)
        1,                                      -- IsActive - bit
        0,                                      -- IsDeleted - bit
        '00000000-0000-0000-0000-000000000000', -- InsertedById - uniqueidentifier
        GETDATE(),                              -- InsertedAt - datetime
        '00000000-0000-0000-0000-000000000000', -- UpdatedById - uniqueidentifier
        GETDATE(),                              -- UpdatedAt - datetime
        '00000000-0000-0000-0000-000000000000'  -- MDEnterpriseId - uniqueidentifier
        );
END;");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "SubDepartmentId", "dbo.MDLocation");
            DropIndex("dbo.UAUCReport", new[] { "SubDepartmentId" });
            DropColumn("dbo.UAUCReport", "SubDepartmentId");
            DropColumn("dbo.UAUCReport", "ClosureRemark");
        }
    }
}
