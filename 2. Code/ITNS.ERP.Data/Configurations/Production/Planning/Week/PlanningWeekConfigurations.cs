using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningWeekConfigurations : EntityTypeConfiguration<PlanningWeek>
    {
        public PlanningWeekConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningWeek");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Machine)
                .WithMany(c => c.PlanningWeek)
                .HasForeignKey(c => c.Cat_MachineId_FK);
              
            this.Property(c => c.Year).IsRequired();
            this.Property(c => c.Week).IsRequired();
            this.Property(c => c.HourDefault).IsRequired();
            this.Property(c => c.HourActual).IsRequired();
            this.Property(c => c.HourPlanning).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
