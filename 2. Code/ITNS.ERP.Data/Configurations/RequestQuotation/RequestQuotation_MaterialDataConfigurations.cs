using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationMaterialDataConfigurations : EntityTypeConfiguration<RequestQuotationMaterialData>
    {
        public RequestQuotationMaterialDataConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_MaterialData");
            this.HasKey<int>(m => m.RequestQuotationID_FK);

            this.HasRequired(c => c.User)
              .WithMany(c => c.RQ_MaterialData)
              .HasForeignKey(c => c.Admin_UserId_FK);

            this.HasRequired(c => c.RQ_Application)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_ApplicationId_FK);

            this.HasRequired(c => c.UnitOfMeasure)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.UnitOfMeasureID_FK);

            this.HasOptional(c => c.RQ_AdhesiveBase)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_AdhesiveBaseId_FK);

            this.HasOptional(c => c.RQ_AdhesiveType)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_AdhesiveTypeId_FK);

            this.HasOptional(c => c.RQ_TypeSupport)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_TypeSupportId_FK);

            this.HasOptional(c => c.RQ_AdhesiveArea)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_AdhesiveAreaId_FK);

            this.HasRequired(c => c.RQ_BusinessType)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_BusinessTypeId_FK);

            this.HasRequired(c => c.RQ_Tolerance)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_ToleranceId_FK);

            this.HasRequired(c => c.RQ_TypeMarket)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_TypeMarketId_FK);

            this.HasRequired(c => c.RQ_Presentation)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_PresentationId_FK);

            this.HasRequired(c => c.RQ_Arrangement)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_ArrangementId_FK);

            this.HasRequired(c => c.RQ_Packaging)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_PackagingId_FK);

            this.HasRequired(c => c.RQ_PPAP)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_PPAPId_FK);

            this.HasRequired(c => c.RQ_LabelIRGSA)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_LabelIRGSAId_FK);

            this.HasRequired(c => c.RQ_TypeFlooring)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_TypeFlooringId_FK);

            this.HasRequired(c => c.RQ_TypeBox)
                .WithMany(c => c.RQ_MaterialData)
                .HasForeignKey(c => c.Cat_RQ_TypeBoxId_FK);

            this.HasRequired(c => c.RQ_DesignBasis)
               .WithMany(c => c.RQ_MaterialData)
               .HasForeignKey(c => c.Cat_RQ_DesignBasisId_FK);

            this.Property(m => m.Admin_UserId_FK).IsRequired();
            this.Property(m => m.NumberPresentationPieces).IsRequired();
            this.Property(m => m.Cat_RQ_ApplicationId_FK).IsRequired();
            this.Property(m => m.Material01).IsRequired().HasMaxLength(120);
            this.Property(m => m.Material02).IsOptional().HasMaxLength(120);
            this.Property(m => m.Material03).IsOptional().HasMaxLength(120);
            this.Property(m => m.WorkingConditions).IsRequired();
            this.Property(m => m.Description).IsRequired().HasMaxLength(250);
            this.Property(m => m.UnitOfMeasureID_FK).IsRequired();
            this.Property(m => m.Adhesive).IsRequired();
            this.Property(m => m.Cat_RQ_AdhesiveBaseId_FK).IsOptional();
            this.Property(m => m.Cat_RQ_AdhesiveTypeId_FK).IsOptional();
            this.Property(m => m.Cat_RQ_TypeSupportId_FK).IsOptional();
            this.Property(m => m.Cat_RQ_AdhesiveAreaId_FK).IsOptional();
            this.Property(m => m.Adhesive).IsRequired();
            this.Property(m => m.QtyMonthly).IsRequired();
            this.Property(m => m.QtyAnnual).IsRequired();
            this.Property(m => m.SingleManufacture).IsRequired();
            this.Property(m => m.ManufacturingProgram).IsRequired();
            this.Property(m => m.TimeReqInProduction).IsRequired();
            this.Property(m => m.NumberOfSamplesForApproval).IsRequired();
            this.Property(m => m.Cat_RQ_BusinessTypeId_FK).IsRequired();
            this.Property(m => m.IsDeliveredDraw).IsRequired();
            this.Property(m => m.IsDeliveredSample).IsRequired();
            this.Property(m => m.IsDeliveredTemplate).IsRequired();
            this.Property(m => m.CurrentReview).IsRequired().HasMaxLength(120);
            this.Property(m => m.MaterialSpecifications).IsRequired().HasMaxLength(120);
            this.Property(m => m.ApplicableStandardInt).IsRequired().HasMaxLength(120);
            this.Property(m => m.Cat_RQ_ToleranceId_FK).IsRequired();
            this.Property(m => m.Cat_RQ_TypeMarketId_FK).IsRequired();
            this.Property(m => m.Cat_RQ_PresentationId_FK).IsRequired();
            this.Property(m => m.IsDesvirado).IsRequired();
            this.Property(m => m.Cat_RQ_ArrangementId_FK).IsRequired();
            this.Property(m => m.Cat_RQ_PackagingId_FK).IsRequired();
            this.Property(m => m.RoHS).IsRequired();
            this.Property(m => m.REACH).IsRequired();
            this.Property(m => m.IMDS).IsRequired();
            this.Property(m => m.UL).IsRequired();
            this.Property(m => m.Cat_RQ_PPAPId_FK).IsRequired();
            this.Property(m => m.APQP).IsRequired();
            this.Property(m => m.CertificateMaterials).IsRequired();
            this.Property(m => m.DimensionalReport).IsRequired();
            this.Property(m => m.Cat_RQ_LabelIRGSAId_FK).IsRequired();
            this.Property(m => m.MasterLabel).IsRequired();
            this.Property(m => m.Cat_RQ_TypeFlooringId_FK).IsRequired();
            this.Property(m => m.Cat_RQ_TypeBoxId_FK).IsRequired();
            this.Property(m => m.PackingList).IsRequired();
            this.Property(m => m.PartSAI).IsRequired().HasMaxLength(120);
            this.Property(m => m.Returned).IsRequired();
            this.Property(m => m.Cat_RQ_DesignBasisId_FK).IsRequired();
            this.Property(m => m.SpecialRequirements).IsRequired().HasMaxLength(250);
            this.Property(m => m.NumberPiecesToDimension).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
