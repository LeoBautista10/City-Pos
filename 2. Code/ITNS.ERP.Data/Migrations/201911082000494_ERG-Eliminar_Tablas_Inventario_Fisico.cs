namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGEliminar_Tablas_Inventario_Fisico : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Inv_Inventory_Status", newName: "Tb_Sys_InventoryStatus");
            DropForeignKey("dbo.Tb_Inv_Inventory", "Inv_StatusId_FK", "dbo.Tb_Inv_Inventory_Status");
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Inv_Inventory", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "Inv_InventoryId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "Inv_StatusId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "Inv_InventoryId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItemId_FK" });
            CreateTable(
                "dbo.Tb_Sys_TypeInventory",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropTable("dbo.Tb_Inv_InventoryCount");
            DropTable("dbo.Tb_Inv_Inventory");
            DropTable("dbo.Tb_Inv_InventoryItem");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        CurrentQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        HeightRemaining = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Inv_Inventory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Inv_StatusId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Inv_InventoryCount",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Shelf = c.Int(nullable: false),
                        Count1 = c.Decimal(precision: 18, scale: 6),
                        Count2 = c.Decimal(precision: 18, scale: 6),
                        Count3 = c.Decimal(precision: 18, scale: 6),
                        CountFinal = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            DropTable("dbo.Tb_Sys_TypeInventory");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItemId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryItem", "Inv_InventoryId_FK");
            CreateIndex("dbo.Tb_Inv_Inventory", "Inv_StatusId_FK");
            CreateIndex("dbo.Tb_Inv_Inventory", "WHS_WarehouseId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "Inv_InventoryId_FK");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory", "Id");
            AddForeignKey("dbo.Tb_Inv_Inventory", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryItem", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory", "Id");
            AddForeignKey("dbo.Tb_Inv_Inventory", "Inv_StatusId_FK", "dbo.Tb_Inv_Inventory_Status", "Id");
            RenameTable(name: "dbo.Tb_Sys_InventoryStatus", newName: "Tb_Inv_Inventory_Status");
        }
    }
}
