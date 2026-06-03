using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class CFDI_InvoiceTransferInformation_GoodsIdentificationGuidesConfigurations:EntityTypeConfiguration<CFDI_InvoiceTransferInformation_GoodsIdentificationGuides>
    {
        public CFDI_InvoiceTransferInformation_GoodsIdentificationGuidesConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceTransferInformation_GoodsdentificationGuides");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CFDI_InvoiceTransferInformation_Goods)
               .WithMany(c => c.CFDI_InvoiceTransferInformation_GoodsIdentificationGuides)
               .HasForeignKey(s => s.CFDI_InvoiceTransferInformation_GoodsId_FK);




            this.Property(a => a.Number).IsRequired().HasMaxLength(30);
            this.Property(a => a.Description).IsRequired().HasMaxLength(1000);
            this.Property(a => a.Weight).IsRequired().HasPrecision(18, 3);

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Created_User).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
