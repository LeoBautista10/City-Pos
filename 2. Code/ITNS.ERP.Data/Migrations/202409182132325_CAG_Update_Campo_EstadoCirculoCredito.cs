namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Update_Campo_EstadoCirculoCredito : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Estado", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Estado", c => c.String(maxLength: 10));
        }
    }
}
