namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Se_agregar_columnas_a_TB_KPi_item_balancefinal_cxp_cxc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_KPIS_ParametersItems", "FinalBalance_CXC", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_KPIS_ParametersItems", "FinalBalance_CXP", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_KPIS_ParametersItems", "FinalBalance_CXP");
            DropColumn("dbo.Tb_KPIS_ParametersItems", "FinalBalance_CXC");
        }
    }
}
