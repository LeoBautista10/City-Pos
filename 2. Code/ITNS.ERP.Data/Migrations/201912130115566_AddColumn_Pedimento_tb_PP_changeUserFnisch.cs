namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddColumn_Pedimento_tb_PP_changeUserFnisch : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "UserFinish_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "UserFinish_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "UserFinish_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "UserFinish_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "UserFinish_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "UserFinish_FK");
        }
    }
}
