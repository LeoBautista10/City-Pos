namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Folios_Log_remove_columns : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_Log", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sv_Folios_Log", "StatusFolioId_FK", "dbo.Tb_Sys_FoliosStatus");
            DropIndex("dbo.Tb_Sv_Folios_Log", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Sv_Folios_Log", new[] { "StatusFolioId_FK" });
            AlterColumn("dbo.Tb_Sv_Folios_Log", "CompanyId_FK", c => c.Int());
            DropColumn("dbo.Tb_Sv_Folios_Log", "StatusFolioId_FK");
            DropColumn("dbo.Tb_Sv_Folios_Log", "TypeChange");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios_Log", "TypeChange", c => c.String());
            AddColumn("dbo.Tb_Sv_Folios_Log", "StatusFolioId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Sv_Folios_Log", "CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios_Log", "StatusFolioId_FK");
            CreateIndex("dbo.Tb_Sv_Folios_Log", "CompanyId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios_Log", "StatusFolioId_FK", "dbo.Tb_Sys_FoliosStatus", "Id");
            AddForeignKey("dbo.Tb_Sv_Folios_Log", "CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
    }
}
