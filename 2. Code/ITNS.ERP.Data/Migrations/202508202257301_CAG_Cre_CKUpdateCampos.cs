namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_CKUpdateCampos : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaAplicacion", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaAplicacion", c => c.DateTime(nullable: false));
        }
    }
}
