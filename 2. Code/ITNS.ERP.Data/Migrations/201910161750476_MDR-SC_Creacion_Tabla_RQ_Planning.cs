namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Creacion_Tabla_RQ_Planning : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Planning",
                c => new
                    {
                        RequestQuotationId_FK = c.Int(nullable: false),
                        SamplesTE = c.Int(nullable: false),
                        ProductionTE = c.Int(nullable: false),
                        CalculationOfMaterial = c.Int(nullable: false),
                        Observation = c.String(nullable: false, maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationId_FK)
                .Index(t => t.RequestQuotationId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Planning", "RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_Planning", new[] { "RequestQuotationId_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_Planning");
        }
    }
}
