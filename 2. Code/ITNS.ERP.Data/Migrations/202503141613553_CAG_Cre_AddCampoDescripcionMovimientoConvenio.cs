namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddCampoDescripcionMovimientoConvenio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_MovimientosCapitalInversionista", "Descripcion", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_MovimientosCapitalInversionista", "Descripcion");
        }
    }
}
