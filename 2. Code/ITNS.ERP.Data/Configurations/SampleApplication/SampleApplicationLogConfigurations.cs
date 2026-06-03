using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
    public class SampleApplicationLogConfigurations : EntityTypeConfiguration<SampleApplicationLog>
    {
        public SampleApplicationLogConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Log");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.SampleApplication)
                .WithMany(c => c.SampleApplicationLog)
                .HasForeignKey(c => c.SampleApplicationId_FK);

            this.HasRequired(c => c.SampleApplicationStatus)
                .WithMany(c => c.SampleApplicationLog)
                .HasForeignKey(c => c.SampleApplicationStatusId_FK);

            this.HasOptional(c => c.CauseRejection)
                .WithMany(c => c.SampleApplicationLog)
                .HasForeignKey(c => c.CauseRejectionId_FK);

            this.HasRequired(c => c.UserDetail)
                .WithMany(c => c.SampleApplicationLog)
                .HasForeignKey(c => c.Created_User);


            this.Property(m => m.SampleApplicationId_FK).IsRequired();
            this.Property(m => m.SampleApplicationStatusId_FK).IsRequired();
            this.Property(m => m.Hours).IsRequired();
            this.Property(m => m.CauseRejectionId_FK).IsOptional();
            this.Property(m => m.DepartmentReject).IsOptional().HasMaxLength(30);
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.DepartmentReturn).IsOptional().HasMaxLength(30);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
        }
    }
}
