namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Arqueo_TotalSystem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_POS_Arqueos", "TotalSystem", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            CreateIndex("dbo.Tb_POS_Arqueos", "Created_User");
            CreateIndex("dbo.Tb_POS_Withdrawal", "Created_User");
            AddForeignKey("dbo.Tb_POS_Arqueos", "Created_User", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_POS_Withdrawal", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_Withdrawal", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_POS_Arqueos", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_POS_Withdrawal", new[] { "Created_User" });
            DropIndex("dbo.Tb_POS_Arqueos", new[] { "Created_User" });
            DropColumn("dbo.Tb_POS_Arqueos", "TotalSystem");
        }
    }
}
