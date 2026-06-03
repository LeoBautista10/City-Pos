namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Rename_Fields_Accounitng : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "PhoneNumberAccounting", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Customer", "Contact_NameAccounting", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Customer", "EmailAccounting", c => c.String());
            AddColumn("dbo.Tb_Cat_Provider", "PhoneNumberAccounting", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Provider", "Contact_NameAccounting", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "EmailAccounting", c => c.String());
            DropColumn("dbo.Tb_Cat_Customer", "PhoneNumberCommercial");
            DropColumn("dbo.Tb_Cat_Customer", "Contact_NameCommercial");
            DropColumn("dbo.Tb_Cat_Customer", "EmailCommercial");
            DropColumn("dbo.Tb_Cat_Provider", "PhoneNumberCommercial");
            DropColumn("dbo.Tb_Cat_Provider", "Contact_NameCommercial");
            DropColumn("dbo.Tb_Cat_Provider", "EmailCommercial");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Provider", "EmailCommercial", c => c.String());
            AddColumn("dbo.Tb_Cat_Provider", "Contact_NameCommercial", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "PhoneNumberCommercial", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Customer", "EmailCommercial", c => c.String());
            AddColumn("dbo.Tb_Cat_Customer", "Contact_NameCommercial", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Customer", "PhoneNumberCommercial", c => c.String(maxLength: 300));
            DropColumn("dbo.Tb_Cat_Provider", "EmailAccounting");
            DropColumn("dbo.Tb_Cat_Provider", "Contact_NameAccounting");
            DropColumn("dbo.Tb_Cat_Provider", "PhoneNumberAccounting");
            DropColumn("dbo.Tb_Cat_Customer", "EmailAccounting");
            DropColumn("dbo.Tb_Cat_Customer", "Contact_NameAccounting");
            DropColumn("dbo.Tb_Cat_Customer", "PhoneNumberAccounting");
        }
    }
}
