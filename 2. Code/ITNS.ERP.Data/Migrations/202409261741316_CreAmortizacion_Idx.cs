namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreAmortizacion_Idx : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Amortizacion", "Idx", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Amortizacion", "Idx");
        }
    }
}
