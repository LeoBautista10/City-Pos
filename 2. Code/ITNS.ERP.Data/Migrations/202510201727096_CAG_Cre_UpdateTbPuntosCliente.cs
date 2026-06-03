namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_UpdateTbPuntosCliente : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_DinamicoPuntosCliente", "Valor", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_DinamicoPuntosCliente", "Valor", c => c.String(nullable: false));
        }
    }
}
