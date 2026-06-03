namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_RetailCustomerTags_BitDiferenciador : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailCustomerTags", "IsTelcel", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailCustomerTags", "IsTelcel");
        }
    }
}
