namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreDispositivo_CelArticulo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelArticulo", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelArticulo");
        }
    }
}
