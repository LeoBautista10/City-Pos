namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGTablas_Inventario_Fisico : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryCount",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Shelf = c.String(),
                        Count1 = c.Decimal(precision: 18, scale: 6),
                        Count2 = c.Decimal(precision: 18, scale: 6),
                        Count3 = c.Decimal(precision: 18, scale: 6),
                        CountFinal = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.Inv_InventoryId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.Inv_InventoryId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_Inv_Inventory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Sys_InventoryStatusId_FK = c.Int(nullable: false),
                        Sys_TypeInventoryId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_InventoryStatus", t => t.Sys_InventoryStatusId_FK)
                .ForeignKey("dbo.Tb_Sys_TypeInventory", t => t.Sys_TypeInventoryId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => new { t.WHS_WarehouseId_FK, t.Folio }, unique: true)
                .Index(t => t.Sys_InventoryStatusId_FK)
                .Index(t => t.Sys_TypeInventoryId_FK);
            
            CreateTable(
                "dbo.Tb_Inv_InventoryItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        CurrentQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.Inv_InventoryId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.Inv_InventoryId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropForeignKey("dbo.Tb_Inv_Inventory", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Inv_Inventory", "Sys_TypeInventoryId_FK", "dbo.Tb_Sys_TypeInventory");
            DropForeignKey("dbo.Tb_Inv_Inventory", "Sys_InventoryStatusId_FK", "dbo.Tb_Sys_InventoryStatus");
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Inv_InventoryItem", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryItem", new[] { "Inv_InventoryId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "Sys_TypeInventoryId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "Sys_InventoryStatusId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK", "Folio" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "Inv_InventoryId_FK" });
            DropTable("dbo.Tb_Inv_InventoryItem");
            DropTable("dbo.Tb_Inv_Inventory");
            DropTable("dbo.Tb_Inv_InventoryCount");
        }
    }
}
