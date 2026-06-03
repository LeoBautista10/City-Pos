namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_CreAuditoria_UpdateCamposMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "NombreScript", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "Resultado", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "Descripcion", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_AuditoriaScripts", "NombreScript", c => c.String(nullable: false, maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_AuditoriaScripts", "NombreScript", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "Descripcion", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "Resultado", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Tb_Cre_AuditoriaResultados", "NombreScript", c => c.String(nullable: false, maxLength: 200));
        }
    }
}
