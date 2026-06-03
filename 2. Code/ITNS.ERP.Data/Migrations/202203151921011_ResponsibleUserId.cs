namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ResponsibleUserId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Account", "ResponsibleUserId", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Account", "ResponsibleUserId");
            AddForeignKey("dbo.Tb_Cat_Account", "ResponsibleUserId", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Account", "ResponsibleUserId", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cat_Account", new[] { "ResponsibleUserId" });
            DropColumn("dbo.Tb_Cat_Account", "ResponsibleUserId");
        }
    }
}
