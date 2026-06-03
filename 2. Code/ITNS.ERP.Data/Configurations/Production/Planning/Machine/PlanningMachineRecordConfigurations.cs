using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningMachineRecordConfigurations : EntityTypeConfiguration<PlanningMachineRecord>
    {
        public PlanningMachineRecordConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningMachineRecord");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningMachine)
                .WithMany(c => c.PlanningMachineRecord)
                .HasForeignKey(c => c.Pln_PlanningMachineId_FK);

           
            this.Property(c => c.Day).IsRequired();
            this.Property(c => c.Quantity).IsRequired();
            this.Property(c => c.Defective);
            this.Property(c => c.Hours).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.LastQuantity).IsOptional();
            this.Property(c => c.LastDefective);
            this.Property(c => c.LastHours).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Observations).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
