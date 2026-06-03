namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RetailPaymentMConcilation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "ConcilationBC", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_POS_BoxCutItem", "Concilation", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_BoxCutItem", "ItsConcilation", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_POS_BoxCutItem", "ItsConcilation");
            DropColumn("dbo.Tb_POS_BoxCutItem", "Concilation");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "ConcilationBC");
        }
    }
}
