namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_fields_provider_customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "PhoneNumberCommercial", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Customer", "Contact_NameCommercial", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Customer", "EmailCommercial", c => c.String());
            AddColumn("dbo.Tb_Cat_Customer", "PhoneNumberLogistics", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Customer", "Contact_NameLogistics", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Customer", "EmailLogistics", c => c.String());
            AddColumn("dbo.Tb_Cat_Provider", "PhoneNumberCommercial", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Provider", "Contact_NameCommercial", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "EmailCommercial", c => c.String());
            AddColumn("dbo.Tb_Cat_Provider", "PhoneNumberLogistics", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Provider", "Contact_NameLogistics", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "EmailLogistics", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Provider", "EmailLogistics");
            DropColumn("dbo.Tb_Cat_Provider", "Contact_NameLogistics");
            DropColumn("dbo.Tb_Cat_Provider", "PhoneNumberLogistics");
            DropColumn("dbo.Tb_Cat_Provider", "EmailCommercial");
            DropColumn("dbo.Tb_Cat_Provider", "Contact_NameCommercial");
            DropColumn("dbo.Tb_Cat_Provider", "PhoneNumberCommercial");
            DropColumn("dbo.Tb_Cat_Customer", "EmailLogistics");
            DropColumn("dbo.Tb_Cat_Customer", "Contact_NameLogistics");
            DropColumn("dbo.Tb_Cat_Customer", "PhoneNumberLogistics");
            DropColumn("dbo.Tb_Cat_Customer", "EmailCommercial");
            DropColumn("dbo.Tb_Cat_Customer", "Contact_NameCommercial");
            DropColumn("dbo.Tb_Cat_Customer", "PhoneNumberCommercial");
        }
    }
}
