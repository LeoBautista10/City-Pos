using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class SA_POSLessPagoBalanceConfigurations : EntityTypeConfiguration<SA_POSLessPagoBalance>
    {
        public SA_POSLessPagoBalanceConfigurations()
        {
            this.ToTable("Tb_SA_POS_LessPagoBalance");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Folio,
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.SA_POSLessPagoBalance)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.HasOptional(a => a.CFDI_Invoice)
                .WithMany(a => a.SA_POSLessPagoBalance)
                .HasForeignKey(a => a.CFDI_InvoiceId_FK);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.TrasanccionDate).IsRequired();
            this.Property(c => c.Status).IsRequired();

            this.Property(c => c.QuantityDevices).IsRequired();
            this.Property(c => c.MetodoFinanciamiento).IsRequired();
            this.Property(c => c.LastSync).IsOptional();

            this.Property(c => c.TotalTickets).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.TotalFactura).IsRequired().HasPrecision(18, 2);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
