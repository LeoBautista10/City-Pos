namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Folios_Log_Breathalyser_FK : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Tb_Sv_Folios_Log_Breathalyser", name: "FolioId_FK", newName: "FolioLogId_FK");
            RenameIndex(table: "dbo.Tb_Sv_Folios_Log_Breathalyser", name: "IX_FolioId_FK", newName: "IX_FolioLogId_FK");
            AddColumn("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioBreathalyserId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioBreathalyserId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioBreathalyserId_FK", "dbo.Tb_Sv_Folios_Breathalyser", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioBreathalyserId_FK", "dbo.Tb_Sv_Folios_Breathalyser");
            DropIndex("dbo.Tb_Sv_Folios_Log_Breathalyser", new[] { "FolioBreathalyserId_FK" });
            DropColumn("dbo.Tb_Sv_Folios_Log_Breathalyser", "FolioBreathalyserId_FK");
            RenameIndex(table: "dbo.Tb_Sv_Folios_Log_Breathalyser", name: "IX_FolioLogId_FK", newName: "IX_FolioId_FK");
            RenameColumn(table: "dbo.Tb_Sv_Folios_Log_Breathalyser", name: "FolioLogId_FK", newName: "FolioId_FK");
        }
    }
}
