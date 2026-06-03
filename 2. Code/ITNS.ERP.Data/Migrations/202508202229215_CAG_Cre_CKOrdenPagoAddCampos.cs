namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_CKOrdenPagoAddCampos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaVencim", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaAplicacion", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaAplicacion");
            DropColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaVencim");
        }
    }
}
