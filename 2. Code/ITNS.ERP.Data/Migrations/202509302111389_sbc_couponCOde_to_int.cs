namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sbc_couponCOde_to_int : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_Coupons", new[] { "Code", "Cat_CompanyId_FK" });
            AlterColumn("dbo.Tb_SA_Coupons", "Code", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_SA_Coupons", new[] { "Code", "Cat_CompanyId_FK" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_Coupons", new[] { "Code", "Cat_CompanyId_FK" });
            AlterColumn("dbo.Tb_SA_Coupons", "Code", c => c.Double(nullable: false));
            CreateIndex("dbo.Tb_SA_Coupons", new[] { "Code", "Cat_CompanyId_FK" }, unique: true);
        }
    }
}
