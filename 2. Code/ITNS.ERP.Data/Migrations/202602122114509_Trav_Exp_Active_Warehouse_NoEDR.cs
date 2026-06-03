namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Trav_Exp_Active_Warehouse_NoEDR : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "NoEDR", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Trav_Card", "Active", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Trav_TypeExpense", "Active", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Trav_TypeExpense", "Active");
            DropColumn("dbo.Tb_Trav_Card", "Active");
            DropColumn("dbo.Tb_WHS_Warehouse", "NoEDR");
        }
    }
}
