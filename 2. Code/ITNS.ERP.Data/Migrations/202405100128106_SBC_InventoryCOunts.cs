namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InventoryCOunts : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "WHS_WarehouseLotItemId_FK" });
            AddColumn("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseItemId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseItemId_FK");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem");
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "WHS_WarehouseItemId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "WHS_WarehouseLotItemId_FK" });
            AlterColumn("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseItemId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK");
        }
    }
}
