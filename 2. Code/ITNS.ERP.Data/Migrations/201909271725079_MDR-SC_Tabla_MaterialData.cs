namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Tabla_MaterialData : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_MaterialData",
                c => new
                    {
                        RequestQuotationID_FK = c.Int(nullable: false),
                        Admin_UserId_FK = c.Int(nullable: false),
                        NumberPresentationPieces = c.Int(nullable: false),
                        Cat_RQ_ApplicationId_FK = c.Int(nullable: false),
                        Material01 = c.String(nullable: false, maxLength: 120),
                        Material02 = c.String(maxLength: 120),
                        Material03 = c.String(maxLength: 120),
                        WorkingConditions = c.Boolean(nullable: false),
                        Description = c.String(nullable: false, maxLength: 250),
                        UnitOfMeasureID_FK = c.Int(nullable: false),
                        Adhesive = c.Boolean(nullable: false),
                        Cat_RQ_AdhesiveBaseId_FK = c.Int(nullable: false),
                        Cat_RQ_AdhesiveTypeId_FK = c.Int(nullable: false),
                        Cat_RQ_TypeSupportId_FK = c.Int(nullable: false),
                        Cat_RQ_AdhesiveAreaId_FK = c.Int(nullable: false),
                        QtyMonthly = c.Int(nullable: false),
                        QtyAnnual = c.Int(nullable: false),
                        SingleManufacture = c.Boolean(nullable: false),
                        ManufacturingProgram = c.Boolean(nullable: false),
                        TimeReqInProduction = c.Int(nullable: false),
                        NumberOfSamplesForApproval = c.Int(nullable: false),
                        Cat_RQ_BusinessTypeId_FK = c.Int(nullable: false),
                        IsDeliveredDraw = c.Boolean(nullable: false),
                        IsDeliveredSample = c.Boolean(nullable: false),
                        IsDeliveredTemplate = c.Boolean(nullable: false),
                        CurrentReview = c.String(nullable: false, maxLength: 120),
                        MaterialSpecifications = c.String(nullable: false, maxLength: 120),
                        ApplicableStandardInt = c.String(nullable: false, maxLength: 120),
                        Cat_RQ_ToleranceId_FK = c.Int(nullable: false),
                        Cat_RQ_TypeMarketId_FK = c.Int(nullable: false),
                        Cat_RQ_PresentationId_FK = c.Int(nullable: false),
                        IsDesvirado = c.Boolean(nullable: false),
                        Cat_RQ_ArrangementId_FK = c.Int(nullable: false),
                        Cat_RQ_PackagingId_FK = c.Int(nullable: false),
                        RoHS = c.Boolean(nullable: false),
                        REACH = c.Boolean(nullable: false),
                        IMDS = c.Boolean(nullable: false),
                        UL = c.Boolean(nullable: false),
                        Cat_RQ_PPAPId_FK = c.Int(nullable: false),
                        APQP = c.Boolean(nullable: false),
                        CertificateMaterials = c.Boolean(nullable: false),
                        DimensionalReport = c.Boolean(nullable: false),
                        Cat_RQ_LabelIRGSAId_FK = c.Int(nullable: false),
                        MasterLabel = c.Boolean(nullable: false),
                        Cat_RQ_TypeFlooringId_FK = c.Int(nullable: false),
                        Cat_RQ_TypeBoxId_FK = c.Int(nullable: false),
                        PackingList = c.Boolean(nullable: false),
                        PartSAI = c.String(nullable: false, maxLength: 120),
                        Returned = c.Boolean(nullable: false),
                        Cat_RQ_DesignBasisId_FK = c.Int(nullable: false),
                        SpecialRequirements = c.String(nullable: false, maxLength: 250),
                        NumberPiecesToDimension = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(nullable: false),
                        Modified_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.RequestQuotationID_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationID_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_AdhesiveArea", t => t.Cat_RQ_AdhesiveAreaId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_AdhesiveBase", t => t.Cat_RQ_AdhesiveBaseId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_AdhesiveType", t => t.Cat_RQ_AdhesiveTypeId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Application", t => t.Cat_RQ_ApplicationId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Arrangement", t => t.Cat_RQ_ArrangementId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_BusinessType", t => t.Cat_RQ_BusinessTypeId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_DesignBasis", t => t.Cat_RQ_DesignBasisId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_LabelIRGSA", t => t.Cat_RQ_LabelIRGSAId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Packaging", t => t.Cat_RQ_PackagingId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_PPAP", t => t.Cat_RQ_PPAPId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Presentation", t => t.Cat_RQ_PresentationId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_Tolerance", t => t.Cat_RQ_ToleranceId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_TypeBox", t => t.Cat_RQ_TypeBoxId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_TypeFlooring", t => t.Cat_RQ_TypeFlooringId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_TypeMarket", t => t.Cat_RQ_TypeMarketId_FK)
                .ForeignKey("dbo.Tb_Cat_RQ_TypeSupport", t => t.Cat_RQ_TypeSupportId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasure", t => t.UnitOfMeasureID_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserId_FK)
                .Index(t => t.RequestQuotationID_FK)
                .Index(t => t.Admin_UserId_FK)
                .Index(t => t.Cat_RQ_ApplicationId_FK)
                .Index(t => t.UnitOfMeasureID_FK)
                .Index(t => t.Cat_RQ_AdhesiveBaseId_FK)
                .Index(t => t.Cat_RQ_AdhesiveTypeId_FK)
                .Index(t => t.Cat_RQ_TypeSupportId_FK)
                .Index(t => t.Cat_RQ_AdhesiveAreaId_FK)
                .Index(t => t.Cat_RQ_BusinessTypeId_FK)
                .Index(t => t.Cat_RQ_ToleranceId_FK)
                .Index(t => t.Cat_RQ_TypeMarketId_FK)
                .Index(t => t.Cat_RQ_PresentationId_FK)
                .Index(t => t.Cat_RQ_ArrangementId_FK)
                .Index(t => t.Cat_RQ_PackagingId_FK)
                .Index(t => t.Cat_RQ_PPAPId_FK)
                .Index(t => t.Cat_RQ_LabelIRGSAId_FK)
                .Index(t => t.Cat_RQ_TypeFlooringId_FK)
                .Index(t => t.Cat_RQ_TypeBoxId_FK)
                .Index(t => t.Cat_RQ_DesignBasisId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Admin_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "UnitOfMeasureID_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeSupportId_FK", "dbo.Tb_Cat_RQ_TypeSupport");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeMarketId_FK", "dbo.Tb_Cat_RQ_TypeMarket");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeFlooringId_FK", "dbo.Tb_Cat_RQ_TypeFlooring");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeBoxId_FK", "dbo.Tb_Cat_RQ_TypeBox");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_ToleranceId_FK", "dbo.Tb_Cat_RQ_Tolerance");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_PresentationId_FK", "dbo.Tb_Cat_RQ_Presentation");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_PPAPId_FK", "dbo.Tb_Cat_RQ_PPAP");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_PackagingId_FK", "dbo.Tb_Cat_RQ_Packaging");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_LabelIRGSAId_FK", "dbo.Tb_Cat_RQ_LabelIRGSA");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_DesignBasisId_FK", "dbo.Tb_Cat_RQ_DesignBasis");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_BusinessTypeId_FK", "dbo.Tb_Cat_RQ_BusinessType");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_ArrangementId_FK", "dbo.Tb_Cat_RQ_Arrangement");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_ApplicationId_FK", "dbo.Tb_Cat_RQ_Application");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveTypeId_FK", "dbo.Tb_Cat_RQ_AdhesiveType");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveBaseId_FK", "dbo.Tb_Cat_RQ_AdhesiveBase");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveAreaId_FK", "dbo.Tb_Cat_RQ_AdhesiveArea");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_MaterialData", "RequestQuotationID_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_DesignBasisId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeBoxId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeFlooringId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_LabelIRGSAId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_PPAPId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_PackagingId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_ArrangementId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_PresentationId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeMarketId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_ToleranceId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_BusinessTypeId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveAreaId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeSupportId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveTypeId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveBaseId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "UnitOfMeasureID_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_ApplicationId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Admin_UserId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "RequestQuotationID_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_MaterialData");
        }
    }
}
