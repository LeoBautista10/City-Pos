namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PackingLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PB_PackingBox_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackingBoxId_FK = c.Int(nullable: false),
                        PackingBoxStatusId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 1000),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PB_PackingBox", t => t.PackingBoxId_FK)
                .ForeignKey("dbo.Tb_Sys_PackingBoxStatus", t => t.PackingBoxStatusId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.PackingBoxId_FK)
                .Index(t => t.PackingBoxStatusId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PB_PackingBox_Log", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_PB_PackingBox_Log", "PackingBoxStatusId_FK", "dbo.Tb_Sys_PackingBoxStatus");
            DropForeignKey("dbo.Tb_PB_PackingBox_Log", "PackingBoxId_FK", "dbo.Tb_PB_PackingBox");
            DropIndex("dbo.Tb_PB_PackingBox_Log", new[] { "Created_User" });
            DropIndex("dbo.Tb_PB_PackingBox_Log", new[] { "PackingBoxStatusId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_Log", new[] { "PackingBoxId_FK" });
            DropTable("dbo.Tb_PB_PackingBox_Log");
        }
    }
}
