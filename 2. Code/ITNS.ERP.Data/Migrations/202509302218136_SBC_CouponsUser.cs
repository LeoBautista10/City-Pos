namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CouponsUser : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_SA_Coupons", "Created_User");
            AddForeignKey("dbo.Tb_SA_Coupons", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Coupons", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_SA_Coupons", new[] { "Created_User" });
        }
    }
}
