using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PreInventoryScheduleGroup2Confgurations : EntityTypeConfiguration<PreInventoryScheduleGroup2>
    {
        public PreInventoryScheduleGroup2Confgurations()
        {
            this.ToTable("Tb_Cat_PreInventory_Schedule_Group2");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.PreInventorySchedule)
                .WithMany(a => a.PreInventoryScheduleGroup2)
                .HasForeignKey(a => a.Cat_PreInventoryScheduleId_Fk);

            this.HasRequired(a => a.Group2)
                .WithMany(a => a.PreInventoryScheduleGroup2)
                .HasForeignKey(a => a.Cat_SubGroupId_Fk);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
