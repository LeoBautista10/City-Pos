namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALPP_Transaccion_Factura_Columna_Amount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_TransactionInvoice", "Amount", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_TransactionInvoice", "Amount");
        }
    }
}
