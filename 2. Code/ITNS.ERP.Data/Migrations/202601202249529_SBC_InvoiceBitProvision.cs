namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InvoiceBitProvision : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ApplyToProvision", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "ApplyToProvision");
        }
    }
}
