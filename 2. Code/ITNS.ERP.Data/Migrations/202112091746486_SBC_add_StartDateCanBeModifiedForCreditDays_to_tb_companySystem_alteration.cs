namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_StartDateCanBeModifiedForCreditDays_to_tb_companySystem_alteration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "StartDateCanBeModifiedForCreditDays", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "StartDateCanBeModifiedForCreditDays");
        }
    }
}
