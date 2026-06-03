namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Constraint : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PerDiemFormat", "OriginId_FK");
            CreateIndex("dbo.Tb_PerDiemFormat", "DestinationId_FK");
            AddForeignKey("dbo.Tb_PerDiemFormat", "DestinationId_FK", "dbo.Tb_Cat_City", "Id");
            AddForeignKey("dbo.Tb_PerDiemFormat", "OriginId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PerDiemFormat", "OriginId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_PerDiemFormat", "DestinationId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "DestinationId_FK" });
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "OriginId_FK" });
        }
    }
}
