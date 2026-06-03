namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NoEDR_TypeInvoiceProvider : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_TypeInvoiceProvider", "NoEDR", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sys_TypeInvoiceProvider", "NoEDR");
        }
    }
}
