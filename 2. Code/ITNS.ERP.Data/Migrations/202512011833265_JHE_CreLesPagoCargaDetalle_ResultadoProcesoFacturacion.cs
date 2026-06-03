namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreLesPagoCargaDetalle_ResultadoProcesoFacturacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_LesPagoCargaDetalle", "ResultadoProcesoFacturacion", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_LesPagoCargaDetalle", "ResultadoProcesoFacturacion");
        }
    }
}
