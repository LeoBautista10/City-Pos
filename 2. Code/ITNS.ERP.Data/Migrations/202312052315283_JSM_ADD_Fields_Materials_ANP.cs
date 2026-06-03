namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_Fields_Materials_ANP : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "Code", c => c.String());
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "Name", c => c.String());
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "ConsumedAmount", c => c.Decimal(precision: 18, scale: 4));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "ConsumedAmount");
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "Name");
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts_Materials", "Code");
        }
    }
}
