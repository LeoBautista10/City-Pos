namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_SA_POSLocation : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSLocation",
                c => new
                    {
                        SA_POSId_FK = c.Int(nullable: false, identity: true),
                        TrackingNumber = c.String(maxLength: 300),
                        Longitud = c.String(maxLength: 300),
                        Latitud = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        SA_POS_Id = c.Int(),
                    })
                .PrimaryKey(t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POS_Id)
                .Index(t => t.SA_POS_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSLocation", "SA_POS_Id", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSLocation", new[] { "SA_POS_Id" });
            DropTable("dbo.Tb_SA_POSLocation");
        }
    }
}
