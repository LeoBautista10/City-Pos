using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PreInventoryScheduleConfigurations : EntityTypeConfiguration<PreInventorySchedule>
    {
        public PreInventoryScheduleConfigurations()
        {
            this.ToTable("Tb_Cat_PreInventory_Schedule");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.PreInventorySchedule)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.PreInventorySchedule)
                .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Group)
                .WithMany(a => a.PreInventorySchedule)
                .HasForeignKey(a => a.Cat_GroupId_Fk);

            this.Property(c => c.Version).IsOptional();
            this.Property(c => c.Active).IsRequired();


            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();



        }
    }
}
