using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationConfigurations : EntityTypeConfiguration<Model.SampleApplication>
    {
        public SampleApplicationConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication");
            this.HasKey<int>(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                , m.Folio
            });

            this.HasOptional(c => c.RequestQuotation)
                .WithMany(c => c.SampleApplication)
                .HasForeignKey(c => c.RequestQuotationId_FK);

            this.HasRequired(c => c.TypeRequest)
                .WithMany(c => c.SampleApplication)
                .HasForeignKey(c => c.TypeRequestId_FK);

            this.HasRequired(c => c.Company)
               .WithMany(c => c.SampleApplication)
               .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(c => c.Status)
                .WithMany(c => c.SampleApplication)
                .HasForeignKey(c => c.StatusId_FK);

            this.HasOptional(c => c.SampleApplicationTooling)
                .WithRequired(c => c.SampleApplication);

            this.HasOptional(c => c.SampleApplicationEnginner)
                .WithRequired(c => c.SampleApplication);

            this.Property(m => m.Folio).IsRequired();
            this.Property(m => m.RequestQuotationId_FK).IsOptional();
            this.Property(m => m.DateApplication).IsRequired();
            this.Property(m => m.DateRequired).IsRequired();
            this.Property(m => m.TypeRequestId_FK).IsRequired();
            this.Property(m => m.Tooling).IsRequired();
            this.Property(m => m.StatusId_FK).IsRequired();
            this.Property(m => m.ObservationsQuality).IsOptional().HasMaxLength(120);
            this.Property(m => m.ANPStatus).IsOptional();
            this.Property(m => m.FolioRelease).IsOptional().HasMaxLength(20);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
