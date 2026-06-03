namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DiasAceptacionSWAP_FechaActivacionCredito : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "FechaActivacionCredito", c => c.DateTime());
            AddColumn("dbo.Tb_Cre_Producto", "DiasAceptacionSwap", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Producto", "DiasAceptacionSwap");
            DropColumn("dbo.Tb_Cre_Credito", "FechaActivacionCredito");
        }
    }
}
