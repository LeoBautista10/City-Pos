using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningWeekLogConfigurations : EntityTypeConfiguration<PlanningWeekLog>
    {
        public PlanningWeekLogConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningWeekLog");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningWeek)
                .WithMany(c => c.PlanningWeekLog)
                .HasForeignKey(c => c.Pln_PlanningWeekId_FK);

            this.HasRequired(s => s.Concept)
                .WithMany(c => c.PlanningWeekLog)
                .HasForeignKey(c => c.Cat_ConceptId_FK); 

            this.Property(c => c.Hours).IsRequired(); 
            this.Property(c => c.Observation).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired(); 
        }
    }
}
