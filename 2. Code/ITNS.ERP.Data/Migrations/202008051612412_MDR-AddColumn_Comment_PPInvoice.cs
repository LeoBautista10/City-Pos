namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAddColumn_Comment_PPInvoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Comment", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "Comment");
        }
    }
}
