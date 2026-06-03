namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class OC_Auto_CustomerComment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Comments", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "OC_Authorization", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "OC_Authorization");
            DropColumn("dbo.Tb_Cat_Customer", "Comments");
        }
    }
}
