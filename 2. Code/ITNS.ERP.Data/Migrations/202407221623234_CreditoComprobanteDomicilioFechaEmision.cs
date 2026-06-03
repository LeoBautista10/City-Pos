namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreditoComprobanteDomicilioFechaEmision : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Comprobantes", "FechaEmision", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Comprobantes", "FechaEmision");
        }
    }
}
