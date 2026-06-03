namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Tb_Sv_Folios_Diagnostics_Solution : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios_Diagnostics_Solution",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                        UserId_Fk = c.Int(nullable: false),
                        Diagnostic = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserId_Fk)
                .Index(t => t.FolioId_FK)
                .Index(t => t.UserId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_Diagnostics_Solution", "UserId_Fk", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sv_Folios_Diagnostics_Solution", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Folios_Diagnostics_Solution", new[] { "UserId_Fk" });
            DropIndex("dbo.Tb_Sv_Folios_Diagnostics_Solution", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_Sv_Folios_Diagnostics_Solution");
        }
    }
}
