namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGTablas_Consolidados_Cambios_Inventario : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_Warehouse_ConsolidatedItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_ConsolidatedId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", t => t.WHS_ConsolidatedId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.WHS_ConsolidatedId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_WHS_Warehouse_Consolidated",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true)
                .Index(t => t.WHS_WarehouseId_FK)
                .Index(t => t.Created_User);
            
            AddColumn("dbo.Tb_WHS_Warehouse_LotItem", "Consolidated", c => c.Boolean());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "InventoryWithShelf", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_ConsolidatedItem", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_WHS_Warehouse_ConsolidatedItem", "WHS_ConsolidatedId_FK", "dbo.Tb_WHS_Warehouse_Consolidated");
            DropForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_WHS_Warehouse_Consolidated", new[] { "Created_User" });
            DropIndex("dbo.Tb_WHS_Warehouse_Consolidated", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse_Consolidated", new[] { "Cat_CompanyId_FK", "Folio" });
            DropIndex("dbo.Tb_WHS_Warehouse_ConsolidatedItem", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse_ConsolidatedItem", new[] { "WHS_ConsolidatedId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "InventoryWithShelf");
            DropColumn("dbo.Tb_WHS_Warehouse_LotItem", "Consolidated");
            DropTable("dbo.Tb_WHS_Warehouse_Consolidated");
            DropTable("dbo.Tb_WHS_Warehouse_ConsolidatedItem");
        }
    }
}
