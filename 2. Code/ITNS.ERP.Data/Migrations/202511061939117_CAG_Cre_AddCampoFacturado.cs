namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddCampoFacturado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Facturado", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Facturado");
        }
    }
}
