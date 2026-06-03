namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RQ_Log_add_FK_CauseRecject : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK");
            AddForeignKey("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK", "dbo.Tb_Cat_Reason", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK", "dbo.Tb_Cat_Reason");
            DropIndex("dbo.Tb_RQ_RequestQuotationLog", new[] { "Cat_CauseRejectionId_FK" });
        }
    }
}
