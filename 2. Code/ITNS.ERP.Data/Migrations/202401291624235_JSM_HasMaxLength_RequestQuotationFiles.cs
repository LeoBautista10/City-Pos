namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_HasMaxLength_RequestQuotationFiles : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_ANP_ApprovalNewProducts_File", "Name", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_File", "Name", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Sam_SampleApplication_File", "Name", c => c.String(nullable: false, maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sam_SampleApplication_File", "Name", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_File", "Name", c => c.String(nullable: false, maxLength: 60));
            AlterColumn("dbo.Tb_ANP_ApprovalNewProducts_File", "Name", c => c.String(nullable: false, maxLength: 120));
        }
    }
}
