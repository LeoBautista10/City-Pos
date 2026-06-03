namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALAmount_in_PPInvoiceOC : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_InvoiceOC", "Amount", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_InvoiceOC", "Amount");
        }
    }
}
