namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRTablas_Muestras_Y_CatalogoTypeRequest : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Adhesive",
                c => new
                    {
                        AdhesiveTypesId_FK = c.Int(nullable: false),
                        SampleApplicationId_FK = c.Int(nullable: false),
                        BatchOfAdhesive = c.String(maxLength: 120),
                        ConsumedAmount = c.Decimal(precision: 18, scale: 2),
                        Id = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.AdhesiveTypesId_FK, t.SampleApplicationId_FK })
                .ForeignKey("dbo.Tb_Cat_RQ_AdhesiveType", t => t.AdhesiveTypesId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.Id)
                .Index(t => t.AdhesiveTypesId_FK)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        RequestQuotationId_FK = c.Int(),
                        DateApplication = c.DateTime(nullable: false),
                        DateRequired = c.DateTime(nullable: false),
                        TypeRequestId_FK = c.Int(nullable: false),
                        Tooling = c.Boolean(nullable: false),
                        StatusId_FK = c.Int(nullable: false),
                        ObservationsQuality = c.String(maxLength: 120),
                        ANPStatus = c.Boolean(),
                        FolioRelease = c.String(maxLength: 20),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication_Status", t => t.StatusId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeRequest", t => t.TypeRequestId_FK)
                .Index(t => t.RequestQuotationId_FK)
                .Index(t => t.TypeRequestId_FK)
                .Index(t => t.StatusId_FK);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Engineer",
                c => new
                    {
                        SampleApplicationId_FK = c.Int(nullable: false),
                        ProductNumber = c.String(nullable: false, maxLength: 120),
                        NumberOfPieces = c.Int(nullable: false),
                        TypeTappet = c.String(nullable: false, maxLength: 120),
                        FullSelected = c.Boolean(nullable: false),
                        MachineId_FK = c.Int(),
                        PresentationId_FK = c.Int(nullable: false),
                        ArrangementId_FK = c.Int(nullable: false),
                        PackagingId_FK = c.Int(nullable: false),
                        Observation = c.String(nullable: false, maxLength: 250),
                        Returned = c.Boolean(nullable: false),
                        Id = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SampleApplicationId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Arrangement", t => t.ArrangementId_FK)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.MachineId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Packaging", t => t.PackagingId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Presentation", t => t.PresentationId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationId_FK)
                .Index(t => t.MachineId_FK)
                .Index(t => t.PresentationId_FK)
                .Index(t => t.ArrangementId_FK)
                .Index(t => t.PackagingId_FK);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SampleApplicationId_FK = c.Int(nullable: false),
                        Department = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationId_FK);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SampleApplicationId_FK = c.Int(nullable: false),
                        SampleApplicationStatusId_FK = c.Int(nullable: false),
                        Hours = c.Int(nullable: false),
                        CauseRejectionId_FK = c.Int(nullable: false),
                        DepartmentReject = c.String(maxLength: 30),
                        Observation = c.String(maxLength: 250),
                        DepartmentReturn = c.String(maxLength: 30),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Reason", t => t.CauseRejectionId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication_Status", t => t.SampleApplicationStatusId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationStatusId_FK)
                .Index(t => t.CauseRejectionId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Status",
                c => new
                    {
                        StatusId = c.Int(nullable: false, identity: true),
                        Status = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.StatusId);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Material",
                c => new
                    {
                        SampleApplicationId_FK = c.Int(nullable: false),
                        ArticleId_FK = c.Int(nullable: false),
                        InStock = c.Boolean(),
                        DateScheduled = c.DateTime(),
                        DateReceived = c.DateTime(),
                        BatchOfMaterial = c.String(maxLength: 120),
                        ConsumedAmount = c.Decimal(precision: 18, scale: 2),
                        Observation = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.SampleApplicationId_FK, t.ArticleId_FK })
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationId_FK)
                .Index(t => t.ArticleId_FK);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Process",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SampleApplicationId_FK = c.Int(nullable: false),
                        MachineId_FK = c.Int(nullable: false),
                        OptionalMachineId_FK = c.Int(),
                        TimeConsumed = c.Decimal(precision: 18, scale: 2),
                        Observation = c.String(maxLength: 250),
                        Order = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.MachineId_FK)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.OptionalMachineId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationId_FK)
                .Index(t => t.MachineId_FK)
                .Index(t => t.OptionalMachineId_FK);
            
            CreateTable(
                "dbo.Tb_Sam_SampleApplication_Tooling",
                c => new
                    {
                        SampleApplicationId_FK = c.Int(nullable: false),
                        FolioTooling = c.String(nullable: false),
                        DateRequired = c.DateTime(),
                        DateReceived = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SampleApplicationId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleApplicationId_FK)
                .Index(t => t.SampleApplicationId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_TypeRequest",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Order = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Prd_ProductionData_History", "SampleApplication_Id", c => c.Int());
            AddColumn("dbo.Tb_Prd_ProductionData", "SampleApplication_Id", c => c.Int());
            CreateIndex("dbo.Tb_Prd_ProductionData", "SampleApplication_Id");
            CreateIndex("dbo.Tb_Prd_ProductionData_History", "SampleApplication_Id");
            AddForeignKey("dbo.Tb_Prd_ProductionData", "SampleApplication_Id", "dbo.Tb_Sam_SampleApplication", "Id");
            AddForeignKey("dbo.Tb_Prd_ProductionData_History", "SampleApplication_Id", "dbo.Tb_Sam_SampleApplication", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Adhesive", "Id", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication", "TypeRequestId_FK", "dbo.Tb_Cat_TypeRequest");
            DropForeignKey("dbo.Tb_Sam_SampleApplication", "StatusId_FK", "dbo.Tb_Sam_SampleApplication_Status");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Tooling", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Process", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Process", "OptionalMachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Process", "MachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Material", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Material", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Log", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Log", "SampleApplicationStatusId_FK", "dbo.Tb_Sam_SampleApplication_Status");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Log", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Log", "CauseRejectionId_FK", "dbo.Tb_Cat_Reason");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_File", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Engineer", "SampleApplicationId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Engineer", "PresentationId_FK", "dbo.Tb_Cat_RQ_Presentation");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Engineer", "PackagingId_FK", "dbo.Tb_Cat_RQ_Packaging");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Engineer", "MachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Engineer", "ArrangementId_FK", "dbo.Tb_Cat_RQ_Arrangement");
            DropForeignKey("dbo.Tb_Sam_SampleApplication", "RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropForeignKey("dbo.Tb_Prd_ProductionData_History", "SampleApplication_Id", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Prd_ProductionData", "SampleApplication_Id", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_Sam_SampleApplication_Adhesive", "AdhesiveTypesId_FK", "dbo.Tb_Cat_RQ_AdhesiveType");
            DropIndex("dbo.Tb_Sam_SampleApplication_Tooling", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Process", new[] { "OptionalMachineId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Process", new[] { "MachineId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Process", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Material", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Material", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "Created_User" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "CauseRejectionId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "SampleApplicationStatusId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Log", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_File", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Engineer", new[] { "PackagingId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Engineer", new[] { "ArrangementId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Engineer", new[] { "PresentationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Engineer", new[] { "MachineId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Engineer", new[] { "SampleApplicationId_FK" });
            DropIndex("dbo.Tb_Prd_ProductionData_History", new[] { "SampleApplication_Id" });
            DropIndex("dbo.Tb_Prd_ProductionData", new[] { "SampleApplication_Id" });
            DropIndex("dbo.Tb_Sam_SampleApplication", new[] { "StatusId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication", new[] { "TypeRequestId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication", new[] { "RequestQuotationId_FK" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Adhesive", new[] { "Id" });
            DropIndex("dbo.Tb_Sam_SampleApplication_Adhesive", new[] { "AdhesiveTypesId_FK" });
            DropColumn("dbo.Tb_Prd_ProductionData", "SampleApplication_Id");
            DropColumn("dbo.Tb_Prd_ProductionData_History", "SampleApplication_Id");
            DropTable("dbo.Tb_Cat_TypeRequest");
            DropTable("dbo.Tb_Sam_SampleApplication_Tooling");
            DropTable("dbo.Tb_Sam_SampleApplication_Process");
            DropTable("dbo.Tb_Sam_SampleApplication_Material");
            DropTable("dbo.Tb_Sam_SampleApplication_Status");
            DropTable("dbo.Tb_Sam_SampleApplication_Log");
            DropTable("dbo.Tb_Sam_SampleApplication_File");
            DropTable("dbo.Tb_Sam_SampleApplication_Engineer");
            DropTable("dbo.Tb_Sam_SampleApplication");
            DropTable("dbo.Tb_Sam_SampleApplication_Adhesive");
        }
    }
}
