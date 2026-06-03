namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Folios_Log_Breathalyser : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios_Log_Breathalyser",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        EntryStatus = c.Int(nullable: false),
                        ExitStatus = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios_Log", t => t.FolioId_FK)
                .Index(t => t.FolioId_FK);
            
            CreateIndex("dbo.Tb_Sv_Folios_Log", "Created_User");
            AddForeignKey("dbo.Tb_Sv_Folios_Log", "Created_User", "dbo.Tb_Admin_User", "Id");
            DropColumn("dbo.Tb_Sv_Folios_Log", "Date");
            DropColumn("dbo.Tb_Sv_Folios_Log", "User");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios_Log", "User", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Sv_Folios_Log", "Date", c => c.DateTime(nullable: false));
            DropForeignKey("dbo.Tb_Sv_Folios_Log", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioId_FK", "dbo.Tb_Sv_Folios_Log");
            DropIndex("dbo.Tb_Sv_Folios_Log_Breathalyser", new[] { "FolioId_FK" });
            DropIndex("dbo.Tb_Sv_Folios_Log", new[] { "Created_User" });
            DropTable("dbo.Tb_Sv_Folios_Log_Breathalyser");
        }
    }
}
