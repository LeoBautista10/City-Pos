namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGPorcentajeGanancia_TextoAlterno_Opcional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_SA_Sale", "ProfitPercentage", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_SA_Sale", "ProfitPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
