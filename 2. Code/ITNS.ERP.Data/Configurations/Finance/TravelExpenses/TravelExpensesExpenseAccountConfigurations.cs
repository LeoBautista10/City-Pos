using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class TravelExpensesExpenseAccountConfigurations: EntityTypeConfiguration<TravelExpensesExpenseAccount>
    {
        public TravelExpensesExpenseAccountConfigurations()
        {
            this.ToTable("Tb_TravelExpensesExpenseAccount");
            this.HasKey(m => m.TravelExpensesId_FK);

            this.HasOptional(s => s.User)
                .WithMany(c => c.TravelExpensesExpenseAccount)
                .HasForeignKey(c => c.UserAdjustedId_FK);

            this.Property(m => m.Comments).IsOptional().HasMaxLength(300);
            this.Property(m => m.AmountToVerify).IsRequired().HasPrecision(18, 4);
            this.Property(m => m.PendingAmountAdministration).IsRequired().HasPrecision(18, 4);
            this.Property(m => m.AdjustTotal).IsOptional().HasPrecision(18, 4);

            this.Property(m => m.FileNameVoucher).IsOptional();
            this.Property(u => u.DateAdjusted).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
