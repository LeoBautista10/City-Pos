namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InvoiceTranferInfo_add_DistanciaRecorrida : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "DistanciaRecorrida", c => c.Decimal(precision: 18, scale: 4));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "DistanciaRecorrida");
        }
    }
}
