namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_CXP_Autorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Bank", "Is_layout", c => c.Boolean(defaultValue:false));
            AddColumn("dbo.Tb_Cat_Provider", "AccountToPaid_MXN", c => c.String(maxLength: 20));
            AddColumn("dbo.Tb_Cat_Provider", "AccountToPaid_USD", c => c.String(maxLength: 20));
            AddColumn("dbo.Tb_Cat_Provider", "AccountToPaid_EUR", c => c.String(maxLength: 20));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "CXP_Autorization", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "CXP_Autorization");
            DropColumn("dbo.Tb_Cat_Provider", "AccountToPaid_EUR");
            DropColumn("dbo.Tb_Cat_Provider", "AccountToPaid_USD");
            DropColumn("dbo.Tb_Cat_Provider", "AccountToPaid_MXN");
            DropColumn("dbo.Tb_Bk_Bank", "Is_layout");
        }
    }
}
