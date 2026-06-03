namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_UpdateCampoNombreConvenio : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.Tb_Cre_ContratosConvenios", "NombreConvenio", "NombreContrato");
        }

        public override void Down()
        {
            RenameColumn("dbo.Tb_Cre_ContratosConvenios", "NombreContrato", "NombreConvenio");
        }
    }
}
