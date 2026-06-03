namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGTablas_Tranferencia_Masiva : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Tran_MassTransfer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Status = c.Boolean(nullable: false),
                        WHS_Start_WarehouseId_FK = c.Int(nullable: false),
                        WHS_End_WarehouseId_FK = c.Int(nullable: false),
                        WithDifferences = c.Boolean(nullable: false),
                        Adjusted = c.Boolean(nullable: false),
                        Admin_Received_UserId_FK = c.Int(),
                        Received_Date = c.DateTime(),
                        Admin_Adjust_UserId_FK = c.Int(),
                        Adjust_Date = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_Adjust_UserId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_Received_UserId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_End_WarehouseId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_Start_WarehouseId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true)
                .Index(t => t.WHS_Start_WarehouseId_FK)
                .Index(t => t.WHS_End_WarehouseId_FK)
                .Index(t => t.Admin_Received_UserId_FK)
                .Index(t => t.Admin_Adjust_UserId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Tran_MassTransferItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tran_MassTransferId_FK = c.Int(nullable: false),
                        WHS_Start_WarehouseLotItemId_FK = c.Int(nullable: false),
                        WHS_End_WarehouseLotItemId_FK = c.Int(),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        RealQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Difference = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Tran_MassTransfer", t => t.Tran_MassTransferId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_End_WarehouseLotItemId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_Start_WarehouseLotItemId_FK)
                .Index(t => t.Tran_MassTransferId_FK)
                .Index(t => t.WHS_Start_WarehouseLotItemId_FK)
                .Index(t => t.WHS_End_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_Tran_MassTransferAdjustment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tran_MassTransferItemId_FK = c.Int(nullable: false),
                        Return = c.Boolean(nullable: false),
                        Cat_ReasonId_FK = c.Int(),
                        Comments = c.String(nullable: false, maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Tran_MassTransferItem", t => t.Tran_MassTransferItemId_FK)
                .ForeignKey("dbo.Tb_Cat_Reason", t => t.Cat_ReasonId_FK)
                .Index(t => t.Tran_MassTransferItemId_FK)
                .Index(t => t.Cat_ReasonId_FK);
            
            AddColumn("dbo.Tb_Cat_Reason", "Group", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "WHS_Start_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "WHS_End_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Admin_Received_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Admin_Adjust_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Tran_MassTransferItem", "WHS_Start_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Tran_MassTransferItem", "WHS_End_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Tran_MassTransferAdjustment", "Cat_ReasonId_FK", "dbo.Tb_Cat_Reason");
            DropForeignKey("dbo.Tb_Tran_MassTransferAdjustment", "Tran_MassTransferItemId_FK", "dbo.Tb_Tran_MassTransferItem");
            DropForeignKey("dbo.Tb_Tran_MassTransferItem", "Tran_MassTransferId_FK", "dbo.Tb_Tran_MassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Tran_MassTransferAdjustment", new[] { "Cat_ReasonId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferAdjustment", new[] { "Tran_MassTransferItemId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItem", new[] { "WHS_End_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItem", new[] { "WHS_Start_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItem", new[] { "Tran_MassTransferId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Created_User" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Admin_Adjust_UserId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Admin_Received_UserId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "WHS_End_WarehouseId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "WHS_Start_WarehouseId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Cat_CompanyId_FK", "Folio" });
            DropColumn("dbo.Tb_Cat_Reason", "Group");
            DropTable("dbo.Tb_Tran_MassTransferAdjustment");
            DropTable("dbo.Tb_Tran_MassTransferItem");
            DropTable("dbo.Tb_Tran_MassTransfer");
        }
    }
}
