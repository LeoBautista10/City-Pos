namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreSolicitud_Estatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Solicitud", "Estatus", c => c.Int());
            AlterColumn("dbo.Tb_Cre_Solicitud", "Resultado", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Solicitud", "Resultado", c => c.String(maxLength: 100));
            DropColumn("dbo.Tb_Cre_Solicitud", "Estatus");
        }
    }
}
