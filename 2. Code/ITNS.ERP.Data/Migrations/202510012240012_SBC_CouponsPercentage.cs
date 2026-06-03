namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CouponsPercentage : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Coupons", "AmountPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Coupons", "AmountPercentage");
        }
    }
}
