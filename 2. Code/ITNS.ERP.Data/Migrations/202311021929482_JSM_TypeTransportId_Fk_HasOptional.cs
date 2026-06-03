namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_TypeTransportId_Fk_HasOptional : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk");
            AddForeignKey("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", "dbo.Tb_Cat_TypeOfTransport", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", "dbo.Tb_Cat_TypeOfTransport");
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "TypeTransportId_Fk" });
        }
    }
}
