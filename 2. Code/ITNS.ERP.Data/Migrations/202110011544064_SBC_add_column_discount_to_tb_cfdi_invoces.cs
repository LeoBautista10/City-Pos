namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class SBC_add_column_discount_to_tb_cfdi_invoces : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "Discount", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_Invoice", "Discount", c => c.Decimal(precision: 18, scale: 6));
        }

        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "Discount");
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "Discount");
        }
    }
}
