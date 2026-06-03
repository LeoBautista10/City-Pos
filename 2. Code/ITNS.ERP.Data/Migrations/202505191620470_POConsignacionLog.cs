namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class POConsignacionLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PO_ConsignacionLogItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        POConsignacionLogId = c.Int(nullable: false),
                        PurchaseOrderItemId = c.Int(nullable: false),
                        Last_UnitCost = c.Decimal(nullable: false, precision: 18, scale: 6),
                        new_UnitCost = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PO_ConsignacionLog", t => t.POConsignacionLogId)
                .ForeignKey("dbo.Tb_PO_PurchaseOrderItem", t => t.PurchaseOrderItemId)
                .Index(t => t.POConsignacionLogId)
                .Index(t => t.PurchaseOrderItemId);
            
            CreateTable(
                "dbo.Tb_PO_ConsignacionLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Last_Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        New_Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_PurchaseOrderId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PO_PurchaseOrderId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_ConsignacionLogItem", "PurchaseOrderItemId", "dbo.Tb_PO_PurchaseOrderItem");
            DropForeignKey("dbo.Tb_PO_ConsignacionLogItem", "POConsignacionLogId", "dbo.Tb_PO_ConsignacionLog");
            DropForeignKey("dbo.Tb_PO_ConsignacionLog", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_PO_ConsignacionLog", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_PO_ConsignacionLog", new[] { "Created_User" });
            DropIndex("dbo.Tb_PO_ConsignacionLog", new[] { "PO_PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_PO_ConsignacionLogItem", new[] { "PurchaseOrderItemId" });
            DropIndex("dbo.Tb_PO_ConsignacionLogItem", new[] { "POConsignacionLogId" });
            DropTable("dbo.Tb_PO_ConsignacionLog");
            DropTable("dbo.Tb_PO_ConsignacionLogItem");
        }
    }
}
