namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class rename_tb_kpis_areas_to_Tb_Sys_KPIS_Areas : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_KPIS_Areas", newName: "Tb_Sys_KPIS_Areas");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Sys_KPIS_Areas", newName: "Tb_KPIS_Areas");
        }
    }
}
