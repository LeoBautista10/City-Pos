namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CFDI_InvoiceItemConfiguration_ObservationsHasMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_CFDI_InvoiceItem", "Observations", c => c.String(maxLength: 1000));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_CFDI_InvoiceItem", "Observations", c => c.String(maxLength: 300));
        }
    }
}
