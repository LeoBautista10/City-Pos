namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCredito_Eliminar_TotalEnganche_EnganchePagado : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_Cre_Credito", "TotalEnganche");
            DropColumn("dbo.Tb_Cre_Credito", "EnganchePagado");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_Credito", "EnganchePagado", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_Credito", "TotalEnganche", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
