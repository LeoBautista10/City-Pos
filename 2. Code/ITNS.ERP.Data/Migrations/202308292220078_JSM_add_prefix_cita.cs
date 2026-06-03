namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_prefix_cita : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDeskAppoiment", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixHelpDeskAppoiment", c => c.String(maxLength: 3));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixHelpDeskAppoiment");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDeskAppoiment");
        }
    }
}
