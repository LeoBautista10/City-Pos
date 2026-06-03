namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreConvenioComisionTransaccionesPagoId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "PagoId", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "PagoId");
        }
    }
}
