using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WithdrawalConfigurations : EntityTypeConfiguration<Withdrawal>
    {
        public WithdrawalConfigurations()
        {
            this.ToTable("Tb_POS_Withdrawal");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.Withdrawal)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Withdrawal)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired(); 
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}