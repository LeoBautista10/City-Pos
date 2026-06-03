namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Tabla_MaterialDataMaterial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_MaterialData_Material",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RequestQuotationId_FK = c.Int(nullable: false),
                        Material = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationId_FK)
                .Index(t => t.RequestQuotationId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData_Material", "RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData_Material", new[] { "RequestQuotationId_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_MaterialData_Material");
        }
    }
}
