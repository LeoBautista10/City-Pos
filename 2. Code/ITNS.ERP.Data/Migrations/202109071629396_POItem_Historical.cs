namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class POItem_Historical : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_WarehousePOItem_Historical",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Year = c.Int(nullable: false),
                        Month = c.Int(nullable: false),
                        Day = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        UnitCost = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PurchaseOrderId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        PurchaseOrderItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PurchaseOrderId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrderItem", t => t.PurchaseOrderItemId_FK)
                .Index(t => t.PurchaseOrderId_FK)
                .Index(t => t.Cat_ArticleId_FK)
                .Index(t => t.PurchaseOrderItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderItemId_FK", "dbo.Tb_PO_PurchaseOrderItem");
            DropForeignKey("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_WHS_WarehousePOItem_Historical", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderItemId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderId_FK" });
            DropTable("dbo.Tb_WHS_WarehousePOItem_Historical");
        }
    }
}
