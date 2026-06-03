namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_POSLOCATION_REMOVE : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_SA_POSLocation", "SA_POS_Id", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSLocation", new[] { "SA_POS_Id" });
            DropColumn("dbo.Tb_SA_POSLocation", "SA_POS_Id");
            DropPrimaryKey("dbo.Tb_SA_POSLocation");
            AddPrimaryKey("dbo.Tb_SA_POSLocation", "SA_POSId_FK");
            AddForeignKey(
                "dbo.Tb_SA_POSLocation",
                "SA_POSId_FK",
                "dbo.Tb_SA_POS",
                "Id"
            );

            CreateIndex("dbo.Tb_SA_POSLocation", "SA_POSId_FK");
        }
        
        public override void Down()
        {
        }
    }
}
