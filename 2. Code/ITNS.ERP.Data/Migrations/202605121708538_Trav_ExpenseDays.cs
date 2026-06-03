namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Trav_ExpenseDays : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Trav_Item", "AllCC", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Trav_Invoice", "Days", c => c.Int());
            AddColumn("dbo.Tb_Trav_TypeExpense", "Days", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Trav_TypeExpense", "Days");
            DropColumn("dbo.Tb_Trav_Invoice", "Days");
            DropColumn("dbo.Tb_Trav_Item", "AllCC");
        }
    }
}
