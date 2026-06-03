using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data
{
    public class BoxCutTransactionConfiguration : EntityTypeConfiguration<BoxCutTransaction>
    {
        public BoxCutTransactionConfiguration()
        {
            this.ToTable("Tb_POS_BoxCutTransaction");
            this.HasKey(m => new { m.Bk_BankTransactionId_FK, m.POS_BoxCutId_FK });

            this.HasRequired(c => c.BankTransaction)
                .WithMany(c => c.BoxCutTransaction)
                .HasForeignKey(c => c.Bk_BankTransactionId_FK);

            this.HasRequired(c => c.BoxCut)
                .WithMany(c => c.BoxCutTransaction)
                .HasForeignKey(c => c.POS_BoxCutId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
        }
    }
}
