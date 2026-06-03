namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPTransactionWarranty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_TransactionInvoice", "Warranty", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_TransactionInvoice", "Warranty");
        }
    }
}
