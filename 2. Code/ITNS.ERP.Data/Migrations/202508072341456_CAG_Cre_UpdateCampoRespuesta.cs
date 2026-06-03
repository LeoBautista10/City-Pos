namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_UpdateCampoRespuesta : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_PreguntasFrecuentes", "Respuesta", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_PreguntasFrecuentes", "Respuesta", c => c.String(nullable: false, maxLength: 1000));
        }
    }
}
