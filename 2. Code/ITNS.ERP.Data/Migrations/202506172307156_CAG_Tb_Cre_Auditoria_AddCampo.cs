namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Tb_Cre_Auditoria_AddCampo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_AuditoriaScripts", "Campos", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_AuditoriaScripts", "Campos");
        }
    }
}
