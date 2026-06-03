namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreSolicitud_Resultado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Solicitud", "Resultado", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Solicitud", "Resultado");
        }
    }
}
