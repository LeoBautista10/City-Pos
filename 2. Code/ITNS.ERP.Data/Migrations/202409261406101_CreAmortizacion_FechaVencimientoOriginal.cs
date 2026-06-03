namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreAmortizacion_FechaVencimientoOriginal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Amortizacion", "FechaVencimientoOriginal", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Amortizacion", "FechaVencimientoOriginal");
        }
    }
}
