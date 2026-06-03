namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Change_Lodging_in_TravelExpenses : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpenses", "Lodging", c => c.Boolean(nullable: false,defaultValue:false));
            DropColumn("dbo.Tb_TravelExpenses", "Deposit");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_TravelExpenses", "Deposit", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_TravelExpenses", "Lodging");
        }
    }
}
