namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_bit_freeprice_tb_company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "FreePrice", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "FreePrice");
        }
    }
}
