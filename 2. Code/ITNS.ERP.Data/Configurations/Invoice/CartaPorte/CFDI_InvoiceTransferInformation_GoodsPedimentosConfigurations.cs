using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class CFDI_InvoiceTransferInformation_GoodsPedimentosConfigurations : EntityTypeConfiguration<CFDI_InvoiceTransferInformation_GoodsPedimentos>
    {
        public CFDI_InvoiceTransferInformation_GoodsPedimentosConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CFDI_InvoiceTransferInformation_Goods)
               .WithMany(c => c.CFDI_InvoiceTransferInformation_GoodsPedimentos)
               .HasForeignKey(s => s.CFDI_InvoiceTransferInformation_GoodsId_FK);

            this.HasOptional(s => s.SAT_CPorte_DocAduaneros)
             .WithMany(c => c.CFDI_InvoiceTransferInformation_GoodsPedimentos)
             .HasForeignKey(s => s.Sys_SAT_CPorte_TipoDocId_FK);



            this.Property(c => c.Pedimento).IsRequired().HasMaxLength(21);
            this.Property(c => c.IdentDocAduanero).IsOptional().HasMaxLength(10);

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Created_User).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
