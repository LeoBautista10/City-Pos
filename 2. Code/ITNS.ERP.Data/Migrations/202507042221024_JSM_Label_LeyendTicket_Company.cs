namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Label_LeyendTicket_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "Label_LeyendTicket", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "Label_LeyendTicket");
        }
    }
}
