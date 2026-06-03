namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailPayMethod_add_ReturnFolioRequired : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "ReturnFolioRequired", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "ReturnFolioRequired");
        }
    }
}
