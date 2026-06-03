using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class AuditInventoryGroupsConfigurations: EntityTypeConfiguration<AuditInventoryGroups>
    {
        public AuditInventoryGroupsConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryGroupsAudit");
            this.HasKey(m => m.Id);
            

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.AuditInventoryGroups)
                .HasForeignKey(a => a.Inv_InventoryId_FK);

            this.HasRequired(a => a.Group)
                .WithMany(a => a.AuditInventoryGroups)
                .HasForeignKey(a => a.Cat_GroupId_FK);

        }

    }
}
