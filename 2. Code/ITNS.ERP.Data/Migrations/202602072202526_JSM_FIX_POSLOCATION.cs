namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_FIX_POSLOCATION : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Tb_SA_POSLocation");

            CreateTable(
                "dbo.Tb_SA_POSLocation",
                c => new
                {
                    SA_POSId_FK = c.Int(nullable: false),
                    TrackingNumber = c.String(maxLength: 300),
                    Longitud = c.String(maxLength: 300),
                    Latitud = c.String(maxLength: 300),
                    Created_User = c.Int(nullable: false),
                    Created_Date = c.DateTime(nullable: false),
                    Modified_User = c.Int(),
                    Modified_Date = c.DateTime()
                })
                .PrimaryKey(t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK);
        }
        
        public override void Down()
        {
        }
    }
}
