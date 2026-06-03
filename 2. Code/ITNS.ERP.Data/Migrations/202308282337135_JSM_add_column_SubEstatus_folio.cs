namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_column_SubEstatus_folio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios", "SubEstatusId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "SubEstatusId_Fk");
            AddForeignKey("dbo.Tb_Sv_Folios", "SubEstatusId_Fk", "dbo.Tb_Sys_FoliosSubStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "SubEstatusId_Fk", "dbo.Tb_Sys_FoliosSubStatus");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "SubEstatusId_Fk" });
            DropColumn("dbo.Tb_Sv_Folios", "SubEstatusId_Fk");
        }
    }
}
