namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Company_pettyCashRequest_starfolio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PettyCashRequests", c => c.Int(nullable: false,defaultValue:1000));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixPettyCashRequests", c => c.String(nullable: false, maxLength: 3, defaultValue:"PCR"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixPettyCashRequests");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PettyCashRequests");
        }
    }
}
