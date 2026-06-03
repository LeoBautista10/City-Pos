namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_COLUMN_FOLIOS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios_Log", "SubStatusFolioId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios_Log", "SubStatusFolioId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios_Log", "SubStatusFolioId_FK", "dbo.Tb_Sys_FoliosSubStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_Log", "SubStatusFolioId_FK", "dbo.Tb_Sys_FoliosSubStatus");
            DropIndex("dbo.Tb_Sv_Folios_Log", new[] { "SubStatusFolioId_FK" });
            DropColumn("dbo.Tb_Sv_Folios_Log", "SubStatusFolioId_FK");
        }
    }
}
