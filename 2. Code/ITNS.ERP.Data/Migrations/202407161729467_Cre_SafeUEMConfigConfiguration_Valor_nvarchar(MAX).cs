namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cre_SafeUEMConfigConfiguration_Valor_nvarcharMAX : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_SafeUEMConfig", "Valor", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_SafeUEMConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
