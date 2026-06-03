namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_PosType_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "POSType", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "POSType");
        }
    }
}
