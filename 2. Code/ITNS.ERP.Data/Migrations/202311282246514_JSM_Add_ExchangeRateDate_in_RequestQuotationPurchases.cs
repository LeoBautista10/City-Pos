namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_ExchangeRateDate_in_RequestQuotationPurchases : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RQ_RequestQuotation_Purchase", "ExchangeRateDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RQ_RequestQuotation_Purchase", "ExchangeRateDate");
        }
    }
}
