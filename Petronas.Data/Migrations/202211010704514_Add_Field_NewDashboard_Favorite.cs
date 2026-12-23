namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Field_NewDashboard_Favorite : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Favorite", "NameDashboard", c => c.String());
            AddColumn("summary.HazardCategory", "AiscObservationSource", c => c.String());
            AddColumn("summary.HazardCategoryExtension", "AiscObservationSource", c => c.String());

            Sql(@"IF ((SELECT COUNT(*) FROM Favorite) > 0)
                BEGIN
                    UPDATE Favorite
                    SET NameDashboard ='insights dashboard'
                END");
        }

        public override void Down()
        {
            DropColumn("summary.HazardCategoryExtension", "AiscObservationSource");
            DropColumn("summary.HazardCategory", "AiscObservationSource");
            DropColumn("dbo.Favorite", "NameDashboard");
        }
    }
}
