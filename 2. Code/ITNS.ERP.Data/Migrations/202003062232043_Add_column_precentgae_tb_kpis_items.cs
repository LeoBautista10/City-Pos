namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_precentgae_tb_kpis_items : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_KPIS_ParametersItems", "PercentageComplete", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_KPIS_ParametersItems", "PercentageComplete");
        }
    }
}
