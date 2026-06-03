namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UserZone : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_User", "Cat_ZoneId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Admin_User", "Cat_ZoneId_FK");
            AddForeignKey("dbo.Tb_Admin_User", "Cat_ZoneId_FK", "dbo.Tb_Cat_Zone", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_User", "Cat_ZoneId_FK", "dbo.Tb_Cat_Zone");
            DropIndex("dbo.Tb_Admin_User", new[] { "Cat_ZoneId_FK" });
            DropColumn("dbo.Tb_Admin_User", "Cat_ZoneId_FK");
        }
    }
}
