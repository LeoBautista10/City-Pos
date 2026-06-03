namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_UpdateConektaOrdenPagoTarjeta : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "TokenId", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "CheckoutId", c => c.String(maxLength: 200));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaVencim", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "FechaVencim", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "CheckoutId", c => c.String(nullable: false, maxLength: 200));
            DropColumn("dbo.Tb_Cre_ConektaTarjetaOrdenDePago", "TokenId");
        }
    }
}
