namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CompanySystemAlteration_DecimalPrecision : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "DecimalPrecision", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "DecimalPrecision");
        }
    }
}
