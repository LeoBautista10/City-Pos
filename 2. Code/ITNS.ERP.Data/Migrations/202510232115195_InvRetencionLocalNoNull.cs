namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InvRetencionLocalNoNull : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvRetencionLocal", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvRetencionLocal", c => c.Boolean());
        }
    }
}
