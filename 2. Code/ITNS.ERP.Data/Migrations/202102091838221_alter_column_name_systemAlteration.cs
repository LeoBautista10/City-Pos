namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_column_name_systemAlteration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Percentage_CostFinancing", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Percentage_MarineInsurance", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Financing");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Insurance");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Insurance", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Financing", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Percentage_MarineInsurance");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Percentage_CostFinancing");
        }
    }
}
