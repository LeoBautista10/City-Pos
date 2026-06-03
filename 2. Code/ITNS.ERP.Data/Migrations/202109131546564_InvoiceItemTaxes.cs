namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InvoiceItemTaxes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_InvoiceItemTaxes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceItemId_FK = c.Int(nullable: false),
                        ValueTaxesId_FK = c.Int(nullable: false),
                        Value = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Percentage = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceItem", t => t.CFDI_InvoiceItemId_FK)
                .ForeignKey("dbo.Tb_Cat_ValueTaxes", t => t.ValueTaxesId_FK)
                .Index(t => t.Id, unique: true)
                .Index(t => t.CFDI_InvoiceItemId_FK)
                .Index(t => t.ValueTaxesId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceItemTaxes", "ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropForeignKey("dbo.Tb_CFDI_InvoiceItemTaxes", "CFDI_InvoiceItemId_FK", "dbo.Tb_CFDI_InvoiceItem");
            DropIndex("dbo.Tb_CFDI_InvoiceItemTaxes", new[] { "ValueTaxesId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceItemTaxes", new[] { "CFDI_InvoiceItemId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceItemTaxes", new[] { "Id" });
            DropTable("dbo.Tb_CFDI_InvoiceItemTaxes");
        }
    }
}
