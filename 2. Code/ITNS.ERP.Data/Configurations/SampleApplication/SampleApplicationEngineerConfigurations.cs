using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationEngineerConfigurations : EntityTypeConfiguration<SampleApplicationEngineer>
    {
        public SampleApplicationEngineerConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Engineer");
            this.HasKey<int>(m => m.SampleApplicationId_FK);

            this.HasOptional(c => c.Machine)
                .WithMany(c => c.Sam_Engineer)
                .HasForeignKey(c => c.MachineId_FK);

            this.HasRequired(c => c.Presentation)
                .WithMany(c => c.Sam_Engineer)
                .HasForeignKey(c => c.PresentationId_FK);

            this.HasRequired(c => c.Arrangement)
                .WithMany(c => c.Sam_Engineer)
                .HasForeignKey(c => c.ArrangementId_FK);

            this.HasRequired(c => c.Packaging)
                .WithMany(c => c.Sam_Engineer)
                .HasForeignKey(c => c.PackagingId_FK);

            this.Property(m => m.ProductNumber).IsRequired().HasMaxLength(120);
            this.Property(m => m.NumberOfPieces).IsRequired();
            this.Property(m => m.TypeTappet).IsRequired().HasMaxLength(120);
            this.Property(m => m.FullSelected).IsRequired();
            this.Property(m => m.Observation).IsRequired().HasMaxLength(250);
            this.Property(m => m.Returned).IsRequired();
            this.Property(m => m.SpecialRequirements).IsOptional().HasMaxLength(250);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
