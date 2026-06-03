namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MontosOriginacionCredito : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "MontoPagoInicial", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "MontoPagoEnganche", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "MontoPagoComisiones", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "MontoPagoDiferencial", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "DiasCancelacion", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "DiasCancelacion");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPagoDiferencial");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPagoComisiones");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPagoEnganche");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPagoInicial");
        }
    }
}
