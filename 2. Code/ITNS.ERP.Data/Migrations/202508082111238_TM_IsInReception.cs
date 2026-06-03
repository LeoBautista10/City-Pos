namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TM_IsInReception : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Tran_MassTransfer", "IsInReception", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "UserReceptionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Tran_MassTransfer", "UserReceptionId_FK");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "UserReceptionId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "UserReceptionId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "UserReceptionId_FK" });
            DropColumn("dbo.Tb_Tran_MassTransfer", "UserReceptionId_FK");
            DropColumn("dbo.Tb_Tran_MassTransfer", "IsInReception");
        }
    }
}
