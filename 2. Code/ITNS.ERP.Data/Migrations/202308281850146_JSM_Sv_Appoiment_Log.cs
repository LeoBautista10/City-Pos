namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Sv_Appoiment_Log : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Appoiment_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        User = c.String(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        FolioId_FK = c.Int(nullable: false),
                        StatusFolioId_FK = c.Int(nullable: false),
                        TypeChange = c.String(),
                        Comment = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_Sys_FoliosStatus", t => t.StatusFolioId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.FolioId_FK)
                .Index(t => t.StatusFolioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Appoiment_Log", "StatusFolioId_FK", "dbo.Tb_Sys_FoliosStatus");
            DropForeignKey("dbo.Tb_Sv_Appoiment_Log", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropForeignKey("dbo.Tb_Sv_Appoiment_Log", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Sv_Appoiment_Log", new[] { "StatusFolioId_FK" });
            DropIndex("dbo.Tb_Sv_Appoiment_Log", new[] { "FolioId_FK" });
            DropIndex("dbo.Tb_Sv_Appoiment_Log", new[] { "CompanyId_FK" });
            DropTable("dbo.Tb_Sv_Appoiment_Log");
        }
    }
}
