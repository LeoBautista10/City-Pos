namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_SampleId_FK_DocumentWarehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_DcW_DocumentWarehouse", "SA_SampleId_FK", c => c.Int());
            CreateIndex("dbo.Tb_DcW_DocumentWarehouse", "SA_SampleId_FK");
            AddForeignKey("dbo.Tb_DcW_DocumentWarehouse", "SA_SampleId_FK", "dbo.Tb_Sam_SampleApplication", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_DcW_DocumentWarehouse", "SA_SampleId_FK", "dbo.Tb_Sam_SampleApplication");
            DropIndex("dbo.Tb_DcW_DocumentWarehouse", new[] { "SA_SampleId_FK" });
            DropColumn("dbo.Tb_DcW_DocumentWarehouse", "SA_SampleId_FK");
        }
    }
}
