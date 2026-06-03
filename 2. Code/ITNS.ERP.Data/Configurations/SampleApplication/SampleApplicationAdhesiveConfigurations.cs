using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationAdhesiveConfigurations : EntityTypeConfiguration<SampleApplicationAdhesive>
    {
        public SampleApplicationAdhesiveConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Adhesive");
            this.HasKey(m => new { m.AdhesiveTypesId_FK, m.SampleApplicationId_FK });

            this.HasRequired(c => c.AdhesiveType)
                  .WithMany(c => c.Sam_Adhesive)
                  .HasForeignKey(c => c.AdhesiveTypesId_FK);

            this.Property(m => m.BatchOfAdhesive).IsOptional().HasMaxLength(120);
            this.Property(m => m.ConsumedAmount).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
