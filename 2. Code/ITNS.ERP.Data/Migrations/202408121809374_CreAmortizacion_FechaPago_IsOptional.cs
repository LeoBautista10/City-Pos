namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreAmortizacion_FechaPago_IsOptional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Amortizacion", "FechaPago", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Amortizacion", "FechaPago", c => c.DateTime(nullable: false));
        }
    }
}
