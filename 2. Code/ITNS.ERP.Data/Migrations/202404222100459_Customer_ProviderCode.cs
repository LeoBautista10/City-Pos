namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Customer_ProviderCode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "ProviderCode", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Customer", "ProviderCode");
        }
    }
}
