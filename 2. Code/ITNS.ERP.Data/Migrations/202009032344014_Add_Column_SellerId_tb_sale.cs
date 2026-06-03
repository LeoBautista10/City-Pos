namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Column_SellerId_tb_sale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "SellerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Sale", "SellerId_FK");
            AddForeignKey("dbo.Tb_SA_Sale", "SellerId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale", "SellerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_SA_Sale", new[] { "SellerId_FK" });
            DropColumn("dbo.Tb_SA_Sale", "SellerId_FK");
        }
    }
}
