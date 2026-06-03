namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_eliminar_MaxLenght_campo_Valor_Tb_Cre_Parametros : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Parametros", "Valor", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Parametros", "Valor", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
