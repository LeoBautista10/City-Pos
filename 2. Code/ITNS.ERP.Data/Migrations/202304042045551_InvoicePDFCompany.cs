namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InvoicePDFCompany : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "InvoicePDF", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "InvoicePDF");
        }
    }
}
