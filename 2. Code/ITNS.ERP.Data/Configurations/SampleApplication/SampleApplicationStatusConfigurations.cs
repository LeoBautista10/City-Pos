using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationStatusConfigurations : EntityTypeConfiguration<SampleApplicationStatus>
    {
        public SampleApplicationStatusConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Status");
            this.HasKey<int>(m => m.StatusId);

            this.Property(m => m.Status).IsRequired().HasMaxLength(120);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
