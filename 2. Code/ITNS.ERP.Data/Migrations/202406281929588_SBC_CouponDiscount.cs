namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CouponDiscount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Coupons", "Discount", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Coupons", "Discount");
        }
    }
}
