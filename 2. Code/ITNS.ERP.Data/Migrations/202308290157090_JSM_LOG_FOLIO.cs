namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_LOG_FOLIO : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Sv_Appoiment_Log", newName: "Tb_Sv_Folios_Log");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Sv_Folios_Log", newName: "Tb_Sv_Appoiment_Log");
        }
    }
}
