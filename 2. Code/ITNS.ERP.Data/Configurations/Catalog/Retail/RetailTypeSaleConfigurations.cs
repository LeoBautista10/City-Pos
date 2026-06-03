using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class RetailTypeSaleConfigurations : EntityTypeConfiguration<RetailTypeSale>
    {
        public RetailTypeSaleConfigurations()
        {
            this.ToTable("Tb_Cat_RetailTypeSale");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Code
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.RetailTypeSale)
                .HasForeignKey(m => m.Cat_CompanyId_FK);


            this.HasOptional(m => m.Customer)
                .WithMany(m => m.RetailTypeSale)
                .HasForeignKey(m => m.Cat_CustomerId_Fk);

            this.HasOptional(m => m.Article)
               .WithMany(m => m.RetailTypeSale)
               .HasForeignKey(m => m.Cat_ArticleId_Insurance);

            this.HasOptional(m => m.ExternalConnection)
              .WithMany(m => m.RetailTypeSale)
              .HasForeignKey(m => m.Cat_ExternalConnection_Id_FK);

            this.HasOptional(m => m.Article_Fee)
                .WithMany(m => m.RetailTypeSale_Fee)
                .HasForeignKey(m => m.Cat_ArticleFeeId_FK);

            this.Property(c => c.Order).IsRequired();
            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.SpecificCustomer).IsRequired();
            this.Property(c => c.FinancialCompanyData).IsOptional();
            this.Property(c => c.ItsAPayment).IsRequired();
            this.Property(c => c.ItsACancel).IsRequired();
            this.Property(c => c.ItsAReturn).IsRequired();
            this.Property(c => c.ItsALayaway).IsRequired();
            this.Property(c => c.ItsASwap).IsRequired();
            this.Property(c => c.MaximumAmountPerPayment).HasPrecision(18, 2);
            this.Property(c => c.IsChips).IsRequired();
            this.Property(c => c.IsTag).IsRequired();
            this.Property(c => c.Invoice).IsRequired();
            this.Property(c => c.Insurance).IsRequired();
            this.Property(c => c.Withdrawal).IsRequired();
            this.Property(c => c.ShowPOS).IsRequired();
            this.Property(c => c.IsItSellingTelephoneRecharges).IsRequired();
            this.Property(c => c.IsTheSaleInSoriana).IsRequired();
            this.Property(c => c.TransaccionFee).IsRequired();
            this.Property(c => c.AmountTransaccionFee).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.ChipGiftOptional).IsRequired();

            this.Property(c => c.IsMaxPaymentPerDay).IsRequired();
            this.Property(u => u.MaxPaymentPerDay).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
