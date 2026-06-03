namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPAdvanceStatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "PP_AdvanceStatusID_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "PP_AdvanceStatusID_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "PP_AdvanceStatusID_FK", "dbo.Tb_Sys_InvoiceStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "PP_AdvanceStatusID_FK", "dbo.Tb_Sys_InvoiceStatus");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "PP_AdvanceStatusID_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "PP_AdvanceStatusID_FK");
        }
    }
}
