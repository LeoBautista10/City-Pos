namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJ_TypeDiscount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Retail_DownPRangeFinancial", "DiscountPercentage_Amount", c => c.Boolean(nullable: false, true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Retail_DownPRangeFinancial", "DiscountPercentage_Amount");
        }
    }
}
