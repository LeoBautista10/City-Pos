namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CancalacionCredito_FoliosAutorizacion_Cobranza : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_LogLlamadas", "CompromisoPago", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_LogLlamadas", "CompromisoPago", c => c.DateTime(nullable: false));
        }
    }
}
