using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WinLostHistoryItemConfigurations : EntityTypeConfiguration<WinLostHistoryItem>
    {
        public WinLostHistoryItemConfigurations()
        {
            this.ToTable("Tb_Re_WinLostHistoryItem");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);

            this.HasRequired(s => s.WinLostHistory)
                .WithMany(c => c.WinLostHistoryItem)
                .HasForeignKey(c => c.WinLostHistoryId_FK);

            this.HasOptional(s => s.CFDI_Invoice)
                .WithMany(c => c.WinLostHistoryItem)
                .HasForeignKey(c => c.CFDI_InvoiceId_FK);

            this.HasOptional(s => s.PPInvoice)
                .WithMany(c => c.WinLostHistoryItem)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.HasOptional(s => s.Bank)
                .WithMany(c => c.WinLostHistoryItem)
                .HasForeignKey(c => c.Cat_BankId_FK);

            this.Property(c => c.ExchangeRate_OR).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate_New).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount_USD).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount_MXN).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount_COM).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount_Dif).IsRequired().HasPrecision(18, 6); 

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
