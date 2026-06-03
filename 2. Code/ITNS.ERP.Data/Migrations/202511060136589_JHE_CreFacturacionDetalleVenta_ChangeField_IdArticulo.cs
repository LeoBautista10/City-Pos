namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreFacturacionDetalleVenta_ChangeField_IdArticulo : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "IdArticulo", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "IdArticulo", c => c.Int(nullable: false));
        }
    }
}
