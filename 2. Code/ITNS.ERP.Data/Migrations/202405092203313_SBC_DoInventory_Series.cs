namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_DoInventory_Series : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItem_OriginalId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItem_ParentId_FK" });
            AddColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseItemId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_OriginalId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_OriginalId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseItemId_FK");
            AddForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem");
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseItemId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItem_ParentId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItem_OriginalId_FK" });
            AlterColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_OriginalId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseItemId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_OriginalId_FK");
        }
    }
}
