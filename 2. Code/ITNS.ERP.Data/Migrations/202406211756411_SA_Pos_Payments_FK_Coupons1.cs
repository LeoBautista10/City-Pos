namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SA_Pos_Payments_FK_Coupons1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "SA_CouponId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPaymentsMethod", "SA_CouponId_FK");
            AddForeignKey("dbo.Tb_SA_POSPaymentsMethod", "SA_CouponId_FK", "dbo.Tb_SA_Coupons", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "SA_CouponId_FK", "dbo.Tb_SA_Coupons");
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "SA_CouponId_FK" });
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "SA_CouponId_FK");
        }
    }
}
