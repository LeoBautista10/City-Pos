namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_Add_AssetsTemExist : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_AssetsTemExist",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssetsId_FK = c.Int(nullable: false),
                        Ori_Cat_DepartmentId_FK = c.Int(nullable: false),
                        Ori_Cat_LocationId_FK = c.Int(nullable: false),
                        Ori_Admin_UserManagerId_FK = c.Int(nullable: false),
                        Des_Cat_DepartmentId_FK = c.Int(nullable: false),
                        Des_Cat_LocationId_FK = c.Int(nullable: false),
                        Des_Admin_UserManagerId_FK = c.Int(nullable: false),
                        Admin_UserAutoriceId_FK = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Return_Date = c.DateTime(),
                        Autorice_Date = c.DateTime(),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Assets", t => t.AssetsId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Des_Cat_DepartmentId_FK)
                .ForeignKey("dbo.Tb_Cat_Location", t => t.Des_Cat_LocationId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Des_Admin_UserManagerId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Ori_Cat_DepartmentId_FK)
                .ForeignKey("dbo.Tb_Cat_Location", t => t.Ori_Cat_LocationId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Ori_Admin_UserManagerId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserAutoriceId_FK)
                .Index(t => t.AssetsId_FK)
                .Index(t => t.Ori_Cat_DepartmentId_FK)
                .Index(t => t.Ori_Cat_LocationId_FK)
                .Index(t => t.Ori_Admin_UserManagerId_FK)
                .Index(t => t.Des_Cat_DepartmentId_FK)
                .Index(t => t.Des_Cat_LocationId_FK)
                .Index(t => t.Des_Admin_UserManagerId_FK)
                .Index(t => t.Admin_UserAutoriceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_AssetsTemExist", "Admin_UserAutoriceId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Ori_Cat_LocationId_FK", "dbo.Tb_Cat_Location");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Ori_Cat_DepartmentId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Des_Cat_LocationId_FK", "dbo.Tb_Cat_Location");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Des_Cat_DepartmentId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_AssetsTemExist", "AssetsId_FK", "dbo.Tb_Assets");
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Admin_UserAutoriceId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Des_Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Des_Cat_LocationId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Des_Cat_DepartmentId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Ori_Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Ori_Cat_LocationId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Ori_Cat_DepartmentId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "AssetsId_FK" });
            DropTable("dbo.Tb_AssetsTemExist");
        }
    }
}
