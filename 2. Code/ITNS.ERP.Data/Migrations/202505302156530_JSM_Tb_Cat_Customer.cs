namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_Customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "InsuranceCompanyCredit", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cat_Customer", "ExtraCredit", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Customer", "ExtraCredit");
            DropColumn("dbo.Tb_Cat_Customer", "InsuranceCompanyCredit");
        }
    }
}
