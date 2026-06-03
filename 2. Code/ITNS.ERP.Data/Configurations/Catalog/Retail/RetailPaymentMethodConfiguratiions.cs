using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RetailPaymentMethodConfiguratiions: EntityTypeConfiguration<RetailPaymentMethod>
    {
        public RetailPaymentMethodConfiguratiions()
        {
            this.ToTable("Tb_Cat_RetailPaymentMethod");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Code
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.RetailPaymentMethod)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.Currency)
               .WithMany(m => m.RetailPaymentMethod)
               .HasForeignKey(m => m.Cat_CurrencyId_FK);


            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.RequireReference).IsRequired();
            this.Property(c => c.RequireVoucher).IsRequired();
            this.Property(c => c.TpbRequired).IsRequired();
            this.Property(c => c.FolioIneRequired).IsRequired();
            this.Property(c => c.ReturnFolioRequired).IsRequired();
            this.Property(c => c.PaymentIsElectronic).IsRequired();
            this.Property(c => c.IsStringReference).IsRequired();
            this.Property(c => c.ItsCoupon).IsRequired();
            this.Property(c => c.LimitPerPayment).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.ItsClubPago).IsRequired();
            this.Property(c => c.ConcilationBC).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
