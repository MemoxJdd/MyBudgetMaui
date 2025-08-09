namespace EntityCodeFirst.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameMustariAdToMusteriAdInMusterisTable1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Musteris", "MusteriAd", c => c.String());
            DropColumn("dbo.Musteris", "MustariAd");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Musteris", "MustariAd", c => c.String());
            DropColumn("dbo.Musteris", "MusteriAd");
        }
    }
}
