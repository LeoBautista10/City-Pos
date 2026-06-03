namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DistancyKM : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "DistancyKM", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_LO_Logistic", "DistancyKM");
        }
    }
}
