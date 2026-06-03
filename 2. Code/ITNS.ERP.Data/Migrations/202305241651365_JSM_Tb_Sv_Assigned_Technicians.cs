namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Sv_Assigned_Technicians : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Assigned_Technicians",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_Fk = c.Int(nullable: false),
                        TechnicalId_Fk = c.Int(nullable: false),
                        StatusId_Fk = c.Int(nullable: false),
                        Comment = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_Fk)
                .ForeignKey("dbo.Tb_Sv_Technical", t => t.TechnicalId_Fk)
                .ForeignKey("dbo.Tb_Sys_TechnicalStatus", t => t.StatusId_Fk)
                .Index(t => t.FolioId_Fk)
                .Index(t => t.TechnicalId_Fk)
                .Index(t => t.StatusId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Assigned_Technicians", "StatusId_Fk", "dbo.Tb_Sys_TechnicalStatus");
            DropForeignKey("dbo.Tb_Sv_Assigned_Technicians", "TechnicalId_Fk", "dbo.Tb_Sv_Technical");
            DropForeignKey("dbo.Tb_Sv_Assigned_Technicians", "FolioId_Fk", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Assigned_Technicians", new[] { "StatusId_Fk" });
            DropIndex("dbo.Tb_Sv_Assigned_Technicians", new[] { "TechnicalId_Fk" });
            DropIndex("dbo.Tb_Sv_Assigned_Technicians", new[] { "FolioId_Fk" });
            DropTable("dbo.Tb_Sv_Assigned_Technicians");
        }
    }
}
