namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRBitExternalEmailSend_Provider_Customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "ExternalEmailSend", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Provider", "ExternalEmailSend", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Provider", "ExternalEmailSend");
            DropColumn("dbo.Tb_Cat_Customer", "ExternalEmailSend");
        }
    }
}
