namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class add_aisc_attachment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "AiscAttachment", c => c.String());

            // add aisc checklist 

            Sql(@"
INSERT INTO dbo.MDChecklist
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
    Type,
    ParentId,
    MDEnterpriseId,
    TypeLevel,
    ColorCode,
    NewMdEnterpriseId,
    ParentEnterpriseChecklistId
)
VALUES
(NEWID(), N'No/poor housekeeping after work completion - Tiada / pengemasan yang lemah selepas selesai kerja',
 N'No/poor housekeeping after work completion - Tiada / pengemasan yang lemah selepas selesai kerja', 1, 0,
 '{00000000-0000-0000-0000-000000000000}', N'2022-11-25T03:45:40.36', '{00000000-0000-0000-0000-000000000000}',
 N'2022-11-25T03:45:40.36', N'Unsafe Act', '{9610fee0-427b-40ad-af7f-a4b05521d9f4}',
 '{d68ddde9-d8ab-4840-8d0c-fea8a56fa057}', N'OPU', NULL, '{d68ddde9-d8ab-4840-8d0c-fea8a56fa057}', NULL);

");
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "AiscAttachment");
        }
    }
}
