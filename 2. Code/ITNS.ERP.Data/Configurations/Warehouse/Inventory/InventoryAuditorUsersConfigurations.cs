using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class InventoryAuditorUsersConfigurations: EntityTypeConfiguration<InventoryAuditorUsers>
    {
        public InventoryAuditorUsersConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryAuditors");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.InventoryId_FK,
                m.UserAuditorId_FK
            }).IsUnique();

            this.HasRequired(a => a.User)
               .WithMany(a => a.InventoryAuditorUsers)
               .HasForeignKey(a => a.UserAuditorId_FK);

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.InventoryAuditorUsers)
                .HasForeignKey(a => a.InventoryId_FK);

        }
    }
}
