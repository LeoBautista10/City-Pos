namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRCambioEn_SampleLog_AceptaNulosAhora : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "CauseRejectionId_FK" });
            AlterColumn("dbo.Tb_Sam_SampleApplication_Log", "CauseRejectionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Sam_SampleApplication_Log", "CauseRejectionId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "CauseRejectionId_FK" });
            AlterColumn("dbo.Tb_Sam_SampleApplication_Log", "CauseRejectionId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sam_SampleApplication_Log", "CauseRejectionId_FK");
        }
    }
}
