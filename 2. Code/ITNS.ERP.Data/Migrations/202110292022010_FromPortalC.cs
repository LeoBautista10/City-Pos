namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FromPortalC : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "FromPortalC", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "FromPortalC");
        }
    }
}
