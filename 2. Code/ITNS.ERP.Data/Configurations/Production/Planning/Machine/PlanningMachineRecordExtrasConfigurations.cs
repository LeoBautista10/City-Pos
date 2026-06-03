using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningMachineRecordExtrasConfigurations : EntityTypeConfiguration<PlanningMachineRecordExtras>
    {
        public PlanningMachineRecordExtrasConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningMachineRecordExtras");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Machine)
                .WithMany(c => c.PlanningMachineRecordExtras)
                .HasForeignKey(c => c.Cat_MachineId_FK);

            this.HasRequired(s => s.Reason)
                .WithMany(c => c.PlanningMachineRecordExtras)
                .HasForeignKey(c => c.Cat_ReasonId_FK);
 

            this.Property(c => c.Year).IsRequired();
            this.Property(c => c.Week).IsRequired();
            this.Property(c => c.Day).IsRequired();
            this.Property(c => c.Hours).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Observations).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
