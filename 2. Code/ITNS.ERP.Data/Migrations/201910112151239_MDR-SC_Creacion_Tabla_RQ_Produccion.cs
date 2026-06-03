namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Creacion_Tabla_RQ_Produccion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Production",
                c => new
                    {
                        RQ_RequestQuotationId_FK = c.Int(nullable: false),
                        ProcessingCapacity = c.Boolean(nullable: false),
                        InstallationCapacity = c.Boolean(nullable: false),
                        EstimatedAmountForMonthlyDelivery = c.Int(nullable: false),
                        PartsHours = c.Int(nullable: false),
                        Time = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Observation = c.String(maxLength: 250),
                        TypeMachinery = c.Boolean(nullable: false),
                        TypeTooling = c.Boolean(nullable: false),
                        Presentation = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RQ_RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RQ_RequestQuotationId_FK)
                .Index(t => t.RQ_RequestQuotationId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Production", "RQ_RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_Production", new[] { "RQ_RequestQuotationId_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_Production");
        }
    }
}
