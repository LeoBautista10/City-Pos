namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Columns_pedimento_TB_Purchases : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Retention", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "RetentionRate", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "RetentionAmount", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_ValueTaxesId_FK", c => c.Int());
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "RetentionAmount", c => c.Decimal(precision: 18, scale: 2));
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_ValueTaxesId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_ValueTaxesId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "RetentionAmount");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_ValueTaxesId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "RetentionAmount");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "RetentionRate");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Retention");
        }
    }
}
