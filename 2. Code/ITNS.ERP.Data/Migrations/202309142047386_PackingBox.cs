namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PackingBox : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PB_PackingBox_PickingItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PB_PackingBoxId_FK = c.Int(nullable: false),
                        PIL_PickingListItemLotId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PB_PackingBox", t => t.PB_PackingBoxId_FK)
                .ForeignKey("dbo.Tb_PiL_PickingListItemLot", t => t.PIL_PickingListItemLotId_FK)
                .Index(t => t.PB_PackingBoxId_FK)
                .Index(t => t.PIL_PickingListItemLotId_FK);
            
            CreateTable(
                "dbo.Tb_PB_PackingBox",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackingBoxStatusId_FK = c.Int(nullable: false),
                        PickingListId_FK = c.Int(nullable: false),
                        ProviderId_FK = c.Int(nullable: false),
                        Folio = c.Int(),
                        NoTracking = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_PackingBoxStatus", t => t.PackingBoxStatusId_FK)
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.PickingListId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.ProviderId_FK)
                .Index(t => t.PackingBoxStatusId_FK)
                .Index(t => t.PickingListId_FK)
                .Index(t => t.ProviderId_FK);
            
            CreateTable(
                "dbo.Tb_PB_PackingBox_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PB_PackingBoxId_FK = c.Int(nullable: false),
                        Name = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PB_PackingBox", t => t.PB_PackingBoxId_FK)
                .Index(t => t.PB_PackingBoxId_FK);
            
            CreateTable(
                "dbo.Tb_PB_PackingBox_WarehouseItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PB_PackingBoxId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PB_PackingBox", t => t.PB_PackingBoxId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.PB_PackingBoxId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_PackingBoxStatus",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PB_PackingBox_PickingItem", "PIL_PickingListItemLotId_FK", "dbo.Tb_PiL_PickingListItemLot");
            DropForeignKey("dbo.Tb_PB_PackingBox_PickingItem", "PB_PackingBoxId_FK", "dbo.Tb_PB_PackingBox");
            DropForeignKey("dbo.Tb_PB_PackingBox", "ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_PB_PackingBox", "PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropForeignKey("dbo.Tb_PB_PackingBox", "PackingBoxStatusId_FK", "dbo.Tb_Sys_PackingBoxStatus");
            DropForeignKey("dbo.Tb_PB_PackingBox_WarehouseItem", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_PB_PackingBox_WarehouseItem", "PB_PackingBoxId_FK", "dbo.Tb_PB_PackingBox");
            DropForeignKey("dbo.Tb_PB_PackingBox_File", "PB_PackingBoxId_FK", "dbo.Tb_PB_PackingBox");
            DropIndex("dbo.Tb_PB_PackingBox_WarehouseItem", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_WarehouseItem", new[] { "PB_PackingBoxId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_File", new[] { "PB_PackingBoxId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox", new[] { "ProviderId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox", new[] { "PickingListId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox", new[] { "PackingBoxStatusId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_PickingItem", new[] { "PIL_PickingListItemLotId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_PickingItem", new[] { "PB_PackingBoxId_FK" });
            DropTable("dbo.Tb_Sys_PackingBoxStatus");
            DropTable("dbo.Tb_PB_PackingBox_WarehouseItem");
            DropTable("dbo.Tb_PB_PackingBox_File");
            DropTable("dbo.Tb_PB_PackingBox");
            DropTable("dbo.Tb_PB_PackingBox_PickingItem");
        }
    }
}
