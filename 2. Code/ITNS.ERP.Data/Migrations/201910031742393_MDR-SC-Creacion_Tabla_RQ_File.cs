namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSCCreacion_Tabla_RQ_File : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RequestQuotationID_FK = c.Int(nullable: false),
                        Department = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 60),
                        Route = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationID_FK)
                .Index(t => t.RequestQuotationID_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_File", "RequestQuotationID_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_File", new[] { "RequestQuotationID_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_File");
        }
    }
}
