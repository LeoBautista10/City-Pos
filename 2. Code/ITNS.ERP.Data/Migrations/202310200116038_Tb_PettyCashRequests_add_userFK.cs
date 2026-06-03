namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_PettyCashRequests_add_userFK : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PettyCashRequests", "Created_User");
            AddForeignKey("dbo.Tb_PettyCashRequests", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequests", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PettyCashRequests", new[] { "Created_User" });
        }
    }
}
