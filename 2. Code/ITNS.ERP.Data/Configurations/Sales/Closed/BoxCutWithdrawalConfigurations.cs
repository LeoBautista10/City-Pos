using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutWithdrawalConfigurations : EntityTypeConfiguration<BoxCutWithdrawal>
    {
        public BoxCutWithdrawalConfigurations()
        {
            this.ToTable("Tb_POS_BoxCutWithdrawal");
            this.HasKey(m => new { m.POS_BoxCutId_FK, m.POS_WithdrawalId_FK });

            this.HasRequired(a => a.BoxCut)
                .WithMany(a => a.BoxCutWithdrawal)
                .HasForeignKey(a => a.POS_BoxCutId_FK);

            this.HasRequired(a => a.Withdrawal)
                .WithMany(a => a.BoxCutWithdrawal)
                .HasForeignKey(a => a.POS_WithdrawalId_FK);
        }
    }
}