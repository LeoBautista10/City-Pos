namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailTypeSAle_FinancialCompanyData : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "FinancialCompanyData", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "FinancialCompanyData");
        }
    }
}
