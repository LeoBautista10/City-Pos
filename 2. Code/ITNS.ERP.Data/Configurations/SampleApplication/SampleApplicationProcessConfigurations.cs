using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.SampleApplication
{
   public class SampleApplicationProcessConfigurations : EntityTypeConfiguration<SampleApplicationProcess>
   {
        public SampleApplicationProcessConfigurations()
        {
            this.ToTable("Tb_Sam_SampleApplication_Process");
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.SampleApplication)
                .WithMany(c => c.SampleApplicationProcesses)
                .HasForeignKey(c => c.SampleApplicationId_FK);

            this.HasRequired(c => c.Machine)
                .WithMany(c => c.Sam_Machine)
                .HasForeignKey(c => c.MachineId_FK);

            this.HasOptional(c => c.OptionalMachine)
                .WithMany(c => c.Sam_OptionalMachine)
                .HasForeignKey(c => c.OptionalMachineId_FK);


            this.Property(m => m.TimeConsumed).IsOptional();
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.Order).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
   }
}
