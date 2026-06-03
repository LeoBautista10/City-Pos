namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERPVenta_PorcentajeGanancia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "ProfitPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Sale", "ProfitPercentage");
        }
    }
}
