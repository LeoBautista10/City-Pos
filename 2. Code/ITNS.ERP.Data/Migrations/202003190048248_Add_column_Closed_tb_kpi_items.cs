namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_Closed_tb_kpi_items : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_KPIS_ParametersItems", "Closed", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_KPIS_ParametersItems", "Closed");
        }
    }
}
