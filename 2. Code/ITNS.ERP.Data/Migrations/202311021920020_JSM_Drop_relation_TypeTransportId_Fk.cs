namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Drop_relation_TypeTransportId_Fk : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", "dbo.Tb_Cat_TypeOfTransport");
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "TypeTransportId_Fk" });
            AlterColumn("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk");
            AddForeignKey("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", "dbo.Tb_Cat_TypeOfTransport", "Id");
        }
    }
}
