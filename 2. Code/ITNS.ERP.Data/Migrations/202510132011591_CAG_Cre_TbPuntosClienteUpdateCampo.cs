namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_TbPuntosClienteUpdateCampo : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_DinamicoPuntosCliente", "Valor", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_DinamicoPuntosCliente", "Valor", c => c.Int(nullable: false));
        }
    }
}
