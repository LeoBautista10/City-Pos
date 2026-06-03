using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Sale_InvoiceToConfigurations : EntityTypeConfiguration<Sale_InvoiceTo>
    {
        public Sale_InvoiceToConfigurations()
        {

            this.ToTable("Tb_SA_Sale_InvoiceTo");
            this.HasKey(m => m.SA_SaleId_FK);


            this.HasOptional(a => a.CityM)
                .WithMany(a => a.Sale_InvoiceTo)
                .HasForeignKey(a => a.Cat_CityId_FK);

            this.HasOptional(a => a.SAT_PaymentMethod)
                .WithMany(a => a.Sale_InvoiceTo)
                .HasForeignKey(a => a.SAT_PaymentMethodId_FK);

            this.HasOptional(a => a.SAT_UseCFDI)
                .WithMany(a => a.Sale_InvoiceTo)
                .HasForeignKey(a => a.SAT_UseCfdiId_FK);

            this.HasOptional(a => a.SAT_WayToPay)
                .WithMany(a => a.Sale_InvoiceTo)
                .HasForeignKey(a => a.SAT_WayToPayId_FK);

            this.HasOptional(a => a.SAT_TaxRegime)
                .WithMany(a => a.Sale_InvoiceTo)
                .HasForeignKey(a => a.SAT_TaxRegime_FK);

            this.Property(c => c.RFC).IsOptional().HasMaxLength(15);
            this.Property(c => c.LegalName).IsOptional().HasMaxLength(250);
            this.Property(c => c.Phone).IsOptional().HasMaxLength(35);
            this.Property(c => c.Street).IsOptional().HasMaxLength(250);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(15);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(15);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(250);
            this.Property(c => c.Address4).IsOptional().HasMaxLength(250);
            this.Property(c => c.PostalCode).IsOptional().HasMaxLength(10);
            this.Property(c => c.City).IsOptional().HasMaxLength(50);
            this.Property(c => c.State).IsOptional().HasMaxLength(30);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(500);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
