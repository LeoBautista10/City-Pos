namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AutoPick : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutoPick", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ExpirationTime", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ExpirationTime");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutoPick");
        }
    }
}
