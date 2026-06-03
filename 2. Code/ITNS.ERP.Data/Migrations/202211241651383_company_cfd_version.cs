namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class company_cfd_version : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "CurrentCfdiVersion", c => c.Int(nullable: false,defaultValue:1));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "CurrentCfdiVersion", c => c.String(nullable: false, maxLength: 4));
        }
    }
}
