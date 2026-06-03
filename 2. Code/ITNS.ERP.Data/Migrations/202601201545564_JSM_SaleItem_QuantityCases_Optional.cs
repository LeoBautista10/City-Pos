namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SaleItem_QuantityCases_Optional : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_SaleItem", "QuantityCases", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_SaleItem", "QuantityCases");
        }
    }
}
