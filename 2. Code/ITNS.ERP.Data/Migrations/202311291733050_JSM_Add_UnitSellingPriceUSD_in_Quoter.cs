namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_UnitSellingPriceUSD_in_Quoter : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPriceUSD", c => c.Decimal(precision: 18, scale: 4));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPriceUSD");
        }
    }
}
