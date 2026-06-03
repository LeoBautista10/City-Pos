namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayjoyBalance_sumatorias : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseCommission", c => c.Decimal(nullable: false, precision: 18, scale: 6, defaultValue:0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseOutOfPocket", c => c.Decimal(nullable: false, precision: 18, scale: 6, defaultValue: 0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentAmount", c => c.Decimal(nullable: false, precision: 18, scale: 6, defaultValue: 0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseAmount", c => c.Decimal(nullable: false, precision: 18, scale: 6, defaultValue: 0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentCommission", c => c.Decimal(nullable: false, precision: 18, scale: 6, defaultValue: 0));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentCommission");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseAmount");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentAmount");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseOutOfPocket");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseCommission");
        }
    }
}
