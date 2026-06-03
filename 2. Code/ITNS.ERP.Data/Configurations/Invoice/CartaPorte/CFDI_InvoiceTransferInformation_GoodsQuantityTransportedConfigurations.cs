using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class CFDI_InvoiceTransferInformation_GoodsQuantityTransportedConfigurations : EntityTypeConfiguration<CFDI_InvoiceTransferInformation_GoodsQuantityTransported>
    {
        public CFDI_InvoiceTransferInformation_GoodsQuantityTransportedConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CFDI_InvoiceTransferInformation_Goods)
               .WithMany(c => c.CFDI_InvoiceTransferInformation_GoodsQuantityTransported)
               .HasForeignKey(s => s.CFDI_InvoiceTransferInformation_GoodsId_FK);

            this.HasOptional(s => s.SAT_CPorte_CveTransporte)
               .WithMany(c => c.CFDI_InvoiceTransferInformation_GoodsQuantityTransported)
               .HasForeignKey(s => s.CvesTransporteId_FK);


            this.Property(a => a.Quantity).IsRequired().HasPrecision(18, 4);
            this.Property(a => a.IDOrigen).IsRequired().HasMaxLength(10);
            this.Property(a => a.IDDestino).IsRequired().HasMaxLength(10);
        }
    }
}
