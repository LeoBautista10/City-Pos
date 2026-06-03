namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_Tb_Admin_User_UserInCharge : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Admin_User_UserInCharge",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserParentId_FK = c.Int(nullable: false),
                        UserChildId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserChildId_Fk)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserParentId_FK)
                .Index(t => t.UserParentId_FK)
                .Index(t => t.UserChildId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_User_UserInCharge", "UserParentId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Admin_User_UserInCharge", "UserChildId_Fk", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Admin_User_UserInCharge", new[] { "UserChildId_Fk" });
            DropIndex("dbo.Tb_Admin_User_UserInCharge", new[] { "UserParentId_FK" });
            DropTable("dbo.Tb_Admin_User_UserInCharge");
        }
    }
}
