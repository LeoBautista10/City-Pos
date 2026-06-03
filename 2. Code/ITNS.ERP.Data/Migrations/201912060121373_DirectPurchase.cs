namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DirectPurchase : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "DescriptionService", c => c.String(maxLength: 1200));
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "DirectPurchase", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "DirectPurchase");
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "DescriptionService");
        }
    }
}
