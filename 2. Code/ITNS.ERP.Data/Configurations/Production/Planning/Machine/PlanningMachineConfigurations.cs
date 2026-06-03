using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningMachineConfigurations : EntityTypeConfiguration<PlanningMachine>
    {
        public PlanningMachineConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningMachine");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Machine)
                .WithMany(c => c.PlanningMachine)
                .HasForeignKey(c => c.Cat_MachineId_FK);

            this.HasRequired(s => s.PlanningWeek)
                .WithMany(c => c.PlanningMachine)
                .HasForeignKey(c => c.Pln_PlanningWeekId_FK);

            this.HasRequired(s => s.PlanningHead)
                .WithMany(c => c.PlanningMachine)
                .HasForeignKey(c => c.Pln_PlanningHeadId_FK);

            this.Property(c => c.DateFinish).IsRequired();
            this.Property(c => c.Hours).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.QtyPize).IsRequired();

            this.Property(m => m.Scheduled).IsOptional();
            this.Property(m => m.Suaje).IsOptional();
            this.Property(m => m.Drawing).IsOptional();
            this.Property(m => m.Printed).IsOptional();
            this.Property(m => m.FinishedProduct).IsOptional();
            this.Property(m => m.Close).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
