using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Bank_FileConfigurations : EntityTypeConfiguration<Bank_File>
    {
        public Bank_FileConfigurations()
        {
            this.ToTable("Tb_BK_BankFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.BankTransaction)
                 .WithMany(a => a.Bank_File)
                 .HasForeignKey(a => a.BK_BankTransactionId_FK);

            this.HasOptional(a => a.TypeInvoiceProvider)
                 .WithMany(a => a.Bank_File)
                 .HasForeignKey(a => a.Cat_TypeInvoiceId_FK);

            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Comment).IsRequired();
            this.Property(u => u.Amount).IsOptional();
            this.Property(u => u.Wthi_IVA).IsRequired();
            this.Property(u => u.IVA).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
