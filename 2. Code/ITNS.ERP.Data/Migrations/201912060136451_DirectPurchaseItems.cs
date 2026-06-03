namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DirectPurchaseItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "DirectPurchase", c => c.Boolean(nullable: false,defaultValue:false));
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "DirectPurchase");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "DirectPurchase", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_PO_PurchaseOrder", "DirectPurchase");
        }
    }
}
