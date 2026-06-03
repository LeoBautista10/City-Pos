namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PO_MultiTax : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PO_PurchaseOrderTaxes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PO_PurchaseOrderId_FK = c.Int(nullable: false),
                        ValueTaxesId_FK = c.Int(nullable: false),
                        ValueTax = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Percentage = c.Boolean(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PO_PurchaseOrderId_FK)
                .ForeignKey("dbo.Tb_Cat_ValueTaxes", t => t.ValueTaxesId_FK)
                .Index(t => new { t.PO_PurchaseOrderId_FK, t.ValueTaxesId_FK });
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderTaxes", "ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropForeignKey("dbo.Tb_PO_PurchaseOrderTaxes", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_PO_PurchaseOrderTaxes", new[] { "PO_PurchaseOrderId_FK", "ValueTaxesId_FK" });
            DropTable("dbo.Tb_PO_PurchaseOrderTaxes");
        }
    }
}
