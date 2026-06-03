namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Cambio_tipo_dato : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Inv_PreInventoryProgram", "Folio", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Inv_PreInventoryProgram", "Folio", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
