using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_Process_MachinesConfigurations : EntityTypeConfiguration<ANP_Process_Machines>
    {
        public ANP_Process_MachinesConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Process_Machines");
            this.HasKey(m => new { m.ANP_ProcessId_FK, m.MachineId_FK });


            this.HasRequired(c => c.Machine)
           .WithMany(c => c.ANP_Process_Machines)
           .HasForeignKey(c => c.MachineId_FK);

            this.HasRequired(c => c.ANP_Process)
           .WithMany(c => c.ANP_Process_Machines)
           .HasForeignKey(c => c.ANP_ProcessId_FK);

            this.Property(m => m.Name).IsOptional();
            this.Property(m => m.Location).IsOptional();
            this.Property(m => m.Order).IsOptional();
            this.Property(m => m.Hours).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
