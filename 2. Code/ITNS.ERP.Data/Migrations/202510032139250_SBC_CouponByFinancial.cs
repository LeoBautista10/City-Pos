namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CouponByFinancial : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Coupons", "OnlyValidForSaleWithFinancial", c => c.Int());
            AddColumn("dbo.Tb_SA_Coupons", "CustomerPhoneNumber", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_SA_Coupons", new[] { "CustomerPhoneNumber", "OnlyValidForSaleWithFinancial", "Created_Date" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_Coupons", new[] { "CustomerPhoneNumber", "OnlyValidForSaleWithFinancial", "Created_Date" });
            DropColumn("dbo.Tb_SA_Coupons", "CustomerPhoneNumber");
            DropColumn("dbo.Tb_SA_Coupons", "OnlyValidForSaleWithFinancial");
        }
    }
}
