namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCancelacionCredito_DatosAdicionales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_CancelacionCredito", "DatosAdicionales", c => c.String(maxLength: 4000));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_CancelacionCredito", "DatosAdicionales");
        }
    }
}
