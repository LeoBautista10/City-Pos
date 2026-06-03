namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_RQ_Parent_Version : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RQ_RequestQuotation", "ParentId_Fk", c => c.Int());
            AddColumn("dbo.Tb_RQ_RequestQuotation", "Version", c => c.Int());
            CreateIndex("dbo.Tb_RQ_RequestQuotation", "ParentId_Fk");
            AddForeignKey("dbo.Tb_RQ_RequestQuotation", "ParentId_Fk", "dbo.Tb_RQ_RequestQuotation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation", "ParentId_Fk", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation", new[] { "ParentId_Fk" });
            DropColumn("dbo.Tb_RQ_RequestQuotation", "Version");
            DropColumn("dbo.Tb_RQ_RequestQuotation", "ParentId_Fk");
        }
    }
}
