using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_ManualConfigurations : EntityTypeConfiguration<CFDI_Manual>
    {
        public CFDI_ManualConfigurations()
        {
            this.ToTable("Tb_CFDI_Manual");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CreatedUser)
                .WithMany(c => c.CFDI_Manual)
                .HasForeignKey(s => s.Created_User);

            this.HasRequired(s => s.SAT_TypeDocument)
                .WithMany(c => c.CFDI_Manual)
                .HasForeignKey(s => s.Sys_TypeDocumentId_FK);

            this.HasRequired(s => s.Company)
              .WithMany(c => c.CFDI_Manual)
              .HasForeignKey(s => s.CompanyId_FK);

            this.HasRequired(s => s.InvoiceStatus)
                .WithMany(c => c.CFDI_Manual)
                .HasForeignKey(s => s.InvoiceStatusId_FK);

            this.HasRequired(s => s.TypeInvoice)
                .WithMany(c => c.CFDI_Manual)
                .HasForeignKey(s => s.Cat_TypeInvoiceId_FK);


            this.HasOptional(s => s.CFDI_Invoice)
                .WithMany(c => c.CFDI_Manual)
                .HasForeignKey(s => s.CFDI_InvoiceId_FK);


            this.Property(a => a.Folio).IsRequired();
            this.Property(a=>a.UUID_New).IsOptional().HasMaxLength(120);
            this.Property(a => a.UUID_OLD).IsRequired().HasMaxLength(120);
            this.Property(a => a.Subtotal).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.Total).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.TotalVAT).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.VAT_Percentaje).IsOptional().HasPrecision(18, 2);
            this.Property(a => a.Customer).IsRequired().HasMaxLength(120);
            this.Property(a => a.RFC_Customer).IsRequired().HasMaxLength(15);
            this.Property(a => a.Currency).IsRequired().HasMaxLength(10);
            this.Property(a => a.IsCancellation).IsRequired();
            this.Property(a => a.Email).IsRequired();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
