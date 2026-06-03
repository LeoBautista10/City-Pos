namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_AddAssetsService : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_AssetsServices",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssetsId_FK = c.Int(nullable: false),
                        Sys_AssetsStatusId_FK = c.Int(nullable: false),
                        Description = c.String(nullable: false),
                        Comment = c.String(nullable: false),
                        DatePrograming = c.DateTime(nullable: false),
                        Admin_UserManagerId_FK = c.Int(nullable: false),
                        Admin_UserNotificationId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Assets", t => t.AssetsId_FK)
                .ForeignKey("dbo.Tb_Sys_AssetsStatus", t => t.Sys_AssetsStatusId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserManagerId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserNotificationId_FK)
                .Index(t => t.AssetsId_FK)
                .Index(t => t.Sys_AssetsStatusId_FK)
                .Index(t => t.Admin_UserManagerId_FK)
                .Index(t => t.Admin_UserNotificationId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsServices", "Sys_AssetsStatusId_FK", "dbo.Tb_Sys_AssetsStatus");
            DropForeignKey("dbo.Tb_AssetsServices", "AssetsId_FK", "dbo.Tb_Assets");
            DropIndex("dbo.Tb_AssetsServices", new[] { "Admin_UserNotificationId_FK" });
            DropIndex("dbo.Tb_AssetsServices", new[] { "Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_AssetsServices", new[] { "Sys_AssetsStatusId_FK" });
            DropIndex("dbo.Tb_AssetsServices", new[] { "AssetsId_FK" });
            DropTable("dbo.Tb_AssetsServices");
        }
    }
}
