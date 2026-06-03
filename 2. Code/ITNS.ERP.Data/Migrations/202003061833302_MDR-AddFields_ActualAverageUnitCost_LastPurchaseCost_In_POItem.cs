namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAddFields_ActualAverageUnitCost_LastPurchaseCost_In_POItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "ActualAverageUnitCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "LastPurchaseCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "LastPurchaseCost");
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "ActualAverageUnitCost");
        }
    }
}
