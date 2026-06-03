namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_column_FreePrice_tb_saleItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_SaleItem", "FreePrice", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_SaleItem", "FreePrice");
        }
    }
}
