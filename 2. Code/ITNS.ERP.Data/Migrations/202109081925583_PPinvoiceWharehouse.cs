namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPinvoiceWharehouse : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderItemId_FK" });
            AddColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PPInvoiceId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "Cat_ArticleId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "Cat_ArticleId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderItemId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "PPInvoiceId_FK");
            AddForeignKey("dbo.Tb_WHS_WarehousePOItem_Historical", "PPInvoiceId_FK", "dbo.Tb_PP_Invoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_WarehousePOItem_Historical", "PPInvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PPInvoiceId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderItemId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_WHS_WarehousePOItem_Historical", new[] { "PurchaseOrderId_FK" });
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderItemId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "Cat_ArticleId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_WHS_WarehousePOItem_Historical", "PPInvoiceId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderItemId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "Cat_ArticleId_FK");
            CreateIndex("dbo.Tb_WHS_WarehousePOItem_Historical", "PurchaseOrderId_FK");
        }
    }
}
