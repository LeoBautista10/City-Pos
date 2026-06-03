namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SA_Coupons_Add_FK_SA_POS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK");
            AddForeignKey("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK", "dbo.Tb_SA_POS", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_Coupons", new[] { "SA_POS_OririginId_FK" });
            DropColumn("dbo.Tb_SA_Coupons", "SA_POS_OririginId_FK");
        }
    }
}
