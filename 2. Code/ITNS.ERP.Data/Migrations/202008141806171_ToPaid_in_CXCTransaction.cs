namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ToPaid_in_CXCTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_TransactionInvoice", "ToPay", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_TransactionInvoice", "ToPay");
        }
    }
}
