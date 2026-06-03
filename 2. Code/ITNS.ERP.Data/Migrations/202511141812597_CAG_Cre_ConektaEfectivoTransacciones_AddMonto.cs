namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_ConektaEfectivoTransacciones_AddMonto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConektaEfectivoTransacciones", "Monto", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_ConektaEfectivoTransacciones", "Monto");
        }
    }
}
