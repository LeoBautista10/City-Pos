namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_sale_invoice_to_add_interiornumbre : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "InteriorNumber", c => c.String(maxLength: 15));
            AlterColumn("dbo.Tb_SA_Sale_InvoiceTo", "OutdoorNumber", c => c.String(maxLength: 15));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_SA_Sale_InvoiceTo", "OutdoorNumber", c => c.String(maxLength: 250));
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "InteriorNumber");
        }
    }
}
