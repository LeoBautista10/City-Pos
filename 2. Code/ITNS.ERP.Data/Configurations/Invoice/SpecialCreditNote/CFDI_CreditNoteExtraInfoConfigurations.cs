using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_CreditNoteExtraInfoConfigurations : EntityTypeConfiguration<CFDI_CreditNoteExtraInfo>
    {
        public CFDI_CreditNoteExtraInfoConfigurations()
        {
            this.ToTable("Tb_CFDI_CreditNoteExtraInfo");
            this.HasKey(m => m.CFDI_InvoiceItemId_FK);

            this.HasOptional(s => s.Warehouse_LotItem)
                .WithMany(c => c.CFDI_CreditNoteExtraInfo)
                .HasForeignKey(c => c.WarehouseLotItemId_FK);

            this.Property(a => a.TotalCases).IsRequired();
            this.Property(a => a.AvgWeight).HasPrecision(18, 2).IsRequired();



        }

    }
}
