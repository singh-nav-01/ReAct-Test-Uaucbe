namespace Petronas.Data.Migrations
{

    public partial class AddPdt2SummaryEXTENSION : DbMigrationBase
    {
        public override void Up()
        {   // Exec SQL change store
            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_EXTENSION.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_CATEGORY_EXTENSION.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_EXTENSION.sql");
        }

        public override void Down()
        {
        }
    }
}
