namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRChangeInFields_POItem_AcceptNull_ActualAverageCost_LastPurchaseCost : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PO_PurchaseOrderItem", "ActualAverageUnitCost", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PO_PurchaseOrderItem", "LastPurchaseCost", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PO_PurchaseOrderItem", "LastPurchaseCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PO_PurchaseOrderItem", "ActualAverageUnitCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
    }
}
