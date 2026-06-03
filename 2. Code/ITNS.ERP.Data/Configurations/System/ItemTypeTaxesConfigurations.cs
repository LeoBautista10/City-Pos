using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public  class ItemTypeTaxesConfigurations : EntityTypeConfiguration<ItemTypeTaxes>
    {
        public ItemTypeTaxesConfigurations()
        {
            this.ToTable("Tb_Sys_ItemTypeTaxes");
            this.HasKey(m => m.Id);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
    
}
