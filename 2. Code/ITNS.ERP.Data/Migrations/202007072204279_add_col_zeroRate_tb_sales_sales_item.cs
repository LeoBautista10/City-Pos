namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_col_zeroRate_tb_sales_sales_item : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "ZeroRate", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_SA_SaleItem", "ZeroRate", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_SaleItem", "ZeroRate");
            DropColumn("dbo.Tb_SA_Sale", "ZeroRate");
        }
    }
}
