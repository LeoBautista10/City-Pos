using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutBillConfigurations : EntityTypeConfiguration<WithdrawalBill>
    {
        public BoxCutBillConfigurations()
        {
            this.ToTable("Tb_POS_WithdrawalBill");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Withdrawal)
                .WithMany(a => a.WithdrawalBill)
                .HasForeignKey(a => a.POS_WithdrawalId_FK);


            this.HasRequired(a => a.CurrencyBill)
                .WithMany(a => a.WithdrawalBill)
                .HasForeignKey(a => a.Cat_CurrencyBillId_FK);

            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}