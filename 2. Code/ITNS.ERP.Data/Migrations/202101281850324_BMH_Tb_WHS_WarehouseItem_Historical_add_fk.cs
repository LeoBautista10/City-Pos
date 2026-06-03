namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BMH_Tb_WHS_WarehouseItem_Historical_add_fk : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PurchaseOrderId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Lot", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "SpecificCost", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Subtotal", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_WHS_WarehouseItem_Historical", "PurchaseOrderId_FK");
            AddForeignKey("dbo.Tb_WHS_WarehouseItem_Historical", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder", "Id");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PO");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PO", c => c.String(nullable: false));
            DropForeignKey("dbo.Tb_WHS_WarehouseItem_Historical", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_WHS_WarehouseItem_Historical", new[] { "PurchaseOrderId_FK" });
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Subtotal", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "SpecificCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Lot", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PurchaseOrderId_FK");
        }
    }
}
