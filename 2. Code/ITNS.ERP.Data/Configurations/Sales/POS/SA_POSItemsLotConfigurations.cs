using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSItemsLotConfigurations : EntityTypeConfiguration<SA_POSItemsLot>
    {
        public SA_POSItemsLotConfigurations()
        {
            this.ToTable("Tb_SA_POSItemsLot");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SA_POSItems)
                .WithMany(a => a.SA_POSItemsLot)
                .HasForeignKey(a => a.SA_POSItemsId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.SA_POSItemsLot)
                .HasForeignKey(a => a.WHS_LotItemId_FK);

            this.Property(c => c.Quantity).IsRequired().HasPrecision(18,6);
            this.Property(u => u.SpecificCost).IsOptional().HasPrecision(18, 6);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
