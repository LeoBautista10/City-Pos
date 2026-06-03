namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_changeType_PerDiemLodging_to_bool : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_TravelExpenses", "PerDiemLodging", c => c.Boolean(defaultValue: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_TravelExpenses", "PerDiemLodging", c => c.Int());
        }
    }
}
