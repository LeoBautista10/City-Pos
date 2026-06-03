namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TravelExpenses_authorization_observations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpenses", "AdminTechnicians_LastObservations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "Administration_LastObservations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "Reservations_LastObservations", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_TravelExpenses", "TravelAllowance_LastObservations", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TravelExpenses", "TravelAllowance_LastObservations");
            DropColumn("dbo.Tb_TravelExpenses", "Reservations_LastObservations");
            DropColumn("dbo.Tb_TravelExpenses", "Administration_LastObservations");
            DropColumn("dbo.Tb_TravelExpenses", "AdminTechnicians_LastObservations");
        }
    }
}
