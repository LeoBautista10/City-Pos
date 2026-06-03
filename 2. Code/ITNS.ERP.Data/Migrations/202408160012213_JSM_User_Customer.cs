namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_User_Customer : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_Cat_Customer", "Created_User");
            AddForeignKey("dbo.Tb_Cat_Customer", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Created_User" });
        }
    }
}
