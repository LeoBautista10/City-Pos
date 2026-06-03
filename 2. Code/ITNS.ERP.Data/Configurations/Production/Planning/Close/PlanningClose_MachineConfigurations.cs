using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningClose_MachineConfigurations : EntityTypeConfiguration<PlanningClose_Machine>
    {
        public PlanningClose_MachineConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningClose_Machine");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningClose)
                .WithMany(c => c.PlanningClose_Machine)
                .HasForeignKey(c => c.Pln_PlanninCloseId_FK);

            this.HasRequired(s => s.Machine)
                .WithMany(c => c.PlanningClose_Machine)
                .HasForeignKey(c => c.Cat_MachineId_FK);

            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Defective).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Hours).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Year).IsRequired();
            this.Property(c => c.Week).IsRequired();
            this.Property(c => c.Day).IsRequired();
            this.Property(c => c.MachineHourCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.MachineCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ManHourCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ManCost).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
