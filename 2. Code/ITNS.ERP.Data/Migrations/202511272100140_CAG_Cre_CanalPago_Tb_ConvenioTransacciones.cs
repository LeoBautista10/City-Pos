namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_CanalPago_Tb_ConvenioTransacciones : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "CanalPago", c => c.Int());
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Facturado");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Facturado", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "CanalPago");
        }
    }
}
