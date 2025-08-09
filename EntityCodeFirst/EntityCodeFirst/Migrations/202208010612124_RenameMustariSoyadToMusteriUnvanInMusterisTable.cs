namespace EntityCodeFirst.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameMustariSoyadToMusteriUnvanInMusterisTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Musteris", "MusteriUnvan", c => c.String());
            DropColumn("dbo.Musteris", "MustariSoyAd");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Musteris", "MustariSoyAd", c => c.String());
            DropColumn("dbo.Musteris", "MusteriUnvan");
        }
    }
}
