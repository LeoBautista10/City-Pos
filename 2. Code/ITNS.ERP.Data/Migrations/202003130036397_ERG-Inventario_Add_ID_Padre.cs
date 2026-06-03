namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGInventario_Add_ID_Padre : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Tb_Inv_InventoryItem", name: "WHS_WarehouseLotItemId_FK", newName: "WHS_WarehouseLotItem_OriginalId_FK");
            RenameIndex(table: "dbo.Tb_Inv_InventoryItem", name: "IX_WHS_WarehouseLotItemId_FK", newName: "IX_WHS_WarehouseLotItem_OriginalId_FK");
            AddColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK");
            AddForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK", "dbo.Tb_WHS_Warehouse_LotItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItem_ParentId_FK" });
            DropColumn("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItem_ParentId_FK");
            RenameIndex(table: "dbo.Tb_Inv_InventoryItem", name: "IX_WHS_WarehouseLotItem_OriginalId_FK", newName: "IX_WHS_WarehouseLotItemId_FK");
            RenameColumn(table: "dbo.Tb_Inv_InventoryItem", name: "WHS_WarehouseLotItem_OriginalId_FK", newName: "WHS_WarehouseLotItemId_FK");
        }
    }
}
