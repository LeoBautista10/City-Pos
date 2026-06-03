namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Admin_UserGroup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Admin_UserGroup",
                c => new
                    {
                        Admin_UserId_FK = c.Int(nullable: false),
                        Tb_Cat_GroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => new { t.Admin_UserId_FK, t.Tb_Cat_GroupId_FK })
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Tb_Cat_GroupId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserId_FK)
                .Index(t => t.Admin_UserId_FK)
                .Index(t => t.Tb_Cat_GroupId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_UserGroup", "Admin_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Admin_UserGroup", "Tb_Cat_GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Tb_Admin_UserGroup", new[] { "Tb_Cat_GroupId_FK" });
            DropIndex("dbo.Tb_Admin_UserGroup", new[] { "Admin_UserId_FK" });
            DropTable("dbo.Tb_Admin_UserGroup");
        }
    }
}
