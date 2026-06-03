namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_PagoAnticipado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "MontoPagoAutorizado", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "VigenciaMontoPagoAutorizado", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "VigenciaMontoPagoAutorizado");
            DropColumn("dbo.Tb_Cre_Credito", "MontoPagoAutorizado");
        }
    }
}
