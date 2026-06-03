namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_ImportRequest_tb_cfd_invoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ImportRequest", c => c.String(maxLength: 25));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "ImportRequest");
        }
    }
}
