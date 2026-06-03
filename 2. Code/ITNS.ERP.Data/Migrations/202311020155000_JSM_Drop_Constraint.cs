namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Drop_Constraint : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_PerDiemFormat", "DestinationId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "DestinationId_FK" });
        }
        
        public override void Down()
        {
            CreateIndex("dbo.Tb_PerDiemFormat", "DestinationId_FK");
            AddForeignKey("dbo.Tb_PerDiemFormat", "DestinationId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
