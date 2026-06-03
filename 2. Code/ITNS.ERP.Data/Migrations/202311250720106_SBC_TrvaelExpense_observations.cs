namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TrvaelExpense_observations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpenses", "ExpenseAccount_LastObservations", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TravelExpenses", "ExpenseAccount_LastObservations");
        }
    }
}
