namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Cre_FacturacionSolicitud_FK_Changes : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "CargaId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "CargaId_FK");
        }
    }
}
