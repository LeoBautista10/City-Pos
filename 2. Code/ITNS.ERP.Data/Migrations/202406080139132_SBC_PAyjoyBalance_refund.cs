namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PAyjoyBalance_refund : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseAmountRefund", c => c.Decimal(nullable: false, precision: 18, scale: 6,defaultValue:0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseOutOfPocketRefund", c => c.Decimal(nullable: false, precision: 18, scale: 6,defaultValue:0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseCommissionRefund", c => c.Decimal(nullable: false, precision: 18, scale: 6,defaultValue:0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentAmountRefund", c => c.Decimal(nullable: false, precision: 18, scale: 6,defaultValue:0));
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentCommissionRefund", c => c.Decimal(nullable: false, precision: 18, scale: 6,defaultValue:0));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentCommissionRefund");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PaymentAmountRefund");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseCommissionRefund");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseOutOfPocketRefund");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "PurchaseAmountRefund");
        }
    }
}
