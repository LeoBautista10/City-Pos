using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationFileConfigurations : EntityTypeConfiguration<SampleApplicationFile>
    {
        public SampleApplicationFileConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_File");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.SampleApplication)
                        .WithMany(c => c.SampleApplicationFile)
                        .HasForeignKey(c => c.SampleApplicationId_FK);


            this.Property(m => m.SampleApplicationId_FK).IsRequired();
            this.Property(m => m.Department).IsRequired();
            this.Property(m => m.Name).IsRequired().HasMaxLength(300);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
