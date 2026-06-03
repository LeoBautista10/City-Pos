namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sendmasstransfer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Tran_MassTransfer", "Admin_Send_UserId_FK", c => c.Int());
            AddColumn("dbo.Tb_Tran_MassTransfer", "Send_Date", c => c.DateTime());
            CreateIndex("dbo.Tb_Tran_MassTransfer", "Admin_Send_UserId_FK");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "Admin_Send_UserId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Admin_Send_UserId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Admin_Send_UserId_FK" });
            DropColumn("dbo.Tb_Tran_MassTransfer", "Send_Date");
            DropColumn("dbo.Tb_Tran_MassTransfer", "Admin_Send_UserId_FK");
        }
    }
}
