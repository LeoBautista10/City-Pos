using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class TransformationMaterialItemLotConfigurations : EntityTypeConfiguration<TransformationMaterialItemLot>
    {
        public TransformationMaterialItemLotConfigurations()
        {
            this.ToTable("Tb_TransformationMaterialItemLot");
            this.HasKey(m => m.Id);
      

            this.HasRequired(a => a.TransformationMaterialItem)
                .WithMany(a => a.TransformationMaterialItemLot)
                .HasForeignKey(a => a.TransformationMaterialItemId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.TransformationMaterialItemLot)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18,6);         

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
