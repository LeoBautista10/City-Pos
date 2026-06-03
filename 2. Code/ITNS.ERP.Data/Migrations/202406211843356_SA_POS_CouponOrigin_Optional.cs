namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SA_POS_CouponOrigin_Optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_Coupons", new[] { "SA_POS_OririginId_FK" });
            AlterColumn("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_Coupons", new[] { "SA_POS_OririginId_FK" });
            AlterColumn("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK");
        }
    }
}
