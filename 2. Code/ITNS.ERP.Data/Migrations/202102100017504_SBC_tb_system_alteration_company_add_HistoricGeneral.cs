namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_system_alteration_company_add_HistoricGeneral : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "HistoricGeneral", c => c.Boolean(nullable: false,defaultValue:true));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "HistoricGeneral", c => c.Boolean());
        }
    }
}
