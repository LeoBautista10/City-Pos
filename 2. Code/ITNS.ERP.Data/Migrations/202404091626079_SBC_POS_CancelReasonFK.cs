namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_CancelReasonFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "ReasonCancelationId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POS", "ReasonCancelationId_FK");
            AddForeignKey("dbo.Tb_SA_POS", "ReasonCancelationId_FK", "dbo.Tb_Cat_RetailReasonForCancellation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS", "ReasonCancelationId_FK", "dbo.Tb_Cat_RetailReasonForCancellation");
            DropIndex("dbo.Tb_SA_POS", new[] { "ReasonCancelationId_FK" });
            DropColumn("dbo.Tb_SA_POS", "ReasonCancelationId_FK");
        }
    }
}
