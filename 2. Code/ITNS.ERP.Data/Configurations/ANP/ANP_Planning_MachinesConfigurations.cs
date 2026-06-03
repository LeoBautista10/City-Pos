using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_Planning_MachinesConfigurations : EntityTypeConfiguration<ANP_Planning_Machines>
    {
        public ANP_Planning_MachinesConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Planning_Machines");
            this.HasKey(m => new { m.ANP_PlanningId_FK, m.MachineId_FK });


            this.HasRequired(c => c.ANP_Planning)
               .WithMany(c => c.ANP_Planning_Machines)
               .HasForeignKey(c => c.ANP_PlanningId_FK);

            this.HasRequired(c => c.Machine)
           .WithMany(c => c.ANP_Planning_Machines)
           .HasForeignKey(c => c.MachineId_FK);


            this.Property(m => m.Location).IsOptional();
            this.Property(m => m.Order).IsOptional();


            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
