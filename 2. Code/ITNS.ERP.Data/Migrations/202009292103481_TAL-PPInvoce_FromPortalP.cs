namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALPPInvoce_FromPortalP : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "FromPortalP", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "FromPortalP");
        }
    }
}
