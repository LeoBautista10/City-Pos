namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fields_retention_tb_invoices : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "Retention", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_Invoice", "RetentionRate", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_Invoice", "RetentionAmount", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "RetentionAmount", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "RetentionAmount");
            DropColumn("dbo.Tb_CFDI_Invoice", "RetentionAmount");
            DropColumn("dbo.Tb_CFDI_Invoice", "RetentionRate");
            DropColumn("dbo.Tb_CFDI_Invoice", "Retention");
        }
    }
}
