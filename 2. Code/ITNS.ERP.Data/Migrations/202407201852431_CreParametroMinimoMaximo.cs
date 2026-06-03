namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreParametroMinimoMaximo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Parametros", "ValorMinimo", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_Parametros", "ValorMaximo", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Parametros", "ValorMaximo");
            DropColumn("dbo.Tb_Cre_Parametros", "ValorMinimo");
        }
    }
}
