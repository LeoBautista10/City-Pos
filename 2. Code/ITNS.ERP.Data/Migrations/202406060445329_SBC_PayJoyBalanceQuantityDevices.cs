namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayJoyBalanceQuantityDevices : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "QuantityDevices", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "QuantityDevices");
        }
    }
}
