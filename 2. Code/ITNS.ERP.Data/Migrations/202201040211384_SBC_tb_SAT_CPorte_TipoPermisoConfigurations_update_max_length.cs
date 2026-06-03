namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_SAT_CPorte_TipoPermisoConfigurations_update_max_length : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Description", c => c.String(nullable: false, maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Description", c => c.String(nullable: false, maxLength: 120));
        }
    }
}
