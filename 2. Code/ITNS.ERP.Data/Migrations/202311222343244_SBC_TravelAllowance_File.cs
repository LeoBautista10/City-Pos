namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TravelAllowance_File : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpenses", "Reservations_Observations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "TravelAllowance_Observations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "TravelAllowance_File", c => c.String(maxLength: 250));
            DropColumn("dbo.Tb_TravelExpenses", "Reservations_LastObservations");
            DropColumn("dbo.Tb_TravelExpenses", "TravelAllowance_LastObservations");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_TravelExpenses", "TravelAllowance_LastObservations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "Reservations_LastObservations", c => c.String(maxLength: 300));
            DropColumn("dbo.Tb_TravelExpenses", "TravelAllowance_File");
            DropColumn("dbo.Tb_TravelExpenses", "TravelAllowance_Observations");
            DropColumn("dbo.Tb_TravelExpenses", "Reservations_Observations");
        }
    }
}
