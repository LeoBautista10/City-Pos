namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class WayToPayInBKTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "Sys_SAT_WayToPayId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "Sys_SAT_WayToPayId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "Sys_SAT_WayToPayId_FK", "dbo.Tb_Sys_SAT_WayToPay", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "Sys_SAT_WayToPayId_FK", "dbo.Tb_Sys_SAT_WayToPay");
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "Sys_SAT_WayToPayId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "Sys_SAT_WayToPayId_FK");
        }
    }
}
