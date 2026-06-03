namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PrefixContract_and_PrefixHelpDesk : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "Contract", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixContract", c => c.String(maxLength: 3));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDesk", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixHelpDesk", c => c.String(maxLength: 3));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixHelpDesk");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDesk");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixContract");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "Contract");
        }
    }
}
