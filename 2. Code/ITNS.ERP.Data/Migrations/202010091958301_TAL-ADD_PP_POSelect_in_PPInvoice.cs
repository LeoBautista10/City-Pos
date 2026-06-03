namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALADD_PP_POSelect_in_PPInvoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "PP_POSelect", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "PP_POSelect");
        }
    }
}
