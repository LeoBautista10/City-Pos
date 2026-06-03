using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class ItemBarcodesConfigurations : EntityTypeConfiguration<ItemBarcodes>
    {
        public ItemBarcodesConfigurations()
        {
            this.ToTable("Tb_Cat_ItemBarcodes");
            this.HasKey(m => m.Id);
           

            this.HasRequired(a => a.BarCodesFromProviders)
                .WithMany(a => a.ItemBarcodes)
                .HasForeignKey(a => a.Cat_BarcodeFromProviderId);

            this.HasRequired(a => a.Article)
               .WithMany(a => a.ItemBarcodes)
               .HasForeignKey(a => a.Cat_ItemId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
