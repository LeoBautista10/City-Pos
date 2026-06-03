namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sbc_tb_cat_company_add_column_cfdi_version : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "CurrentCfdiVersion", c => c.String(nullable: false, maxLength: 4, defaultValue:"3.3"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "CurrentCfdiVersion");
        }
    }
}
