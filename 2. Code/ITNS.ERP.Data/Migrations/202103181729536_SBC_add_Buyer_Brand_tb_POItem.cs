namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_Buyer_Brand_tb_POItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "Cat_BrandId_FK", c => c.Int());
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "Cat_BuyerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrderItem", "Cat_BrandId_FK");
            CreateIndex("dbo.Tb_PO_PurchaseOrderItem", "Cat_BuyerId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrderItem", "Cat_BrandId_FK", "dbo.Tb_Cat_Brand", "Id");
            AddForeignKey("dbo.Tb_PO_PurchaseOrderItem", "Cat_BuyerId_FK", "dbo.Tb_Cat_Buyers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderItem", "Cat_BuyerId_FK", "dbo.Tb_Cat_Buyers");
            DropForeignKey("dbo.Tb_PO_PurchaseOrderItem", "Cat_BrandId_FK", "dbo.Tb_Cat_Brand");
            DropIndex("dbo.Tb_PO_PurchaseOrderItem", new[] { "Cat_BuyerId_FK" });
            DropIndex("dbo.Tb_PO_PurchaseOrderItem", new[] { "Cat_BrandId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "Cat_BuyerId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "Cat_BrandId_FK");
        }
    }
}
