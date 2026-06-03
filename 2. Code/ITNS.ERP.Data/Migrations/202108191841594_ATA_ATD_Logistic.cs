namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ATA_ATD_Logistic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "ATD", c => c.DateTime());
            AddColumn("dbo.Tb_LO_Logistic", "ATA", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_LO_Logistic", "ATA");
            DropColumn("dbo.Tb_LO_Logistic", "ATD");
        }
    }
}
