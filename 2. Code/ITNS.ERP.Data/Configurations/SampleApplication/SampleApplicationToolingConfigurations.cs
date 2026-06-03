using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationToolingConfigurations : EntityTypeConfiguration<SampleApplicationTooling>
    {
        public SampleApplicationToolingConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Tooling");
            this.HasKey<int>(m => m.SampleApplicationId_FK);

            this.Property(m => m.FolioTooling).IsRequired();
            this.Property(m => m.DateRequired).IsOptional();
            this.Property(m => m.DateReceived).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
