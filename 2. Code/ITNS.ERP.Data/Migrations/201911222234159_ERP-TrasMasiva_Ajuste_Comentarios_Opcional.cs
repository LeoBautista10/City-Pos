namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERPTrasMasiva_Ajuste_Comentarios_Opcional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Tran_MassTransferAdjustment", "Comments", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Tran_MassTransferAdjustment", "Comments", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
