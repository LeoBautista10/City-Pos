using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class TravelExpensesExpenseAccountItemConfigurations: EntityTypeConfiguration<TravelExpensesExpenseAccountItem>
    {
        public TravelExpensesExpenseAccountItemConfigurations()
        {
            this.ToTable("Tb_TravelExpensesExpenseAccountItem");
            this.HasKey(m => m.Id);


            this.HasRequired(s => s.TravelExpensesExpenseAccount)
                .WithMany(c => c.TravelExpensesExpenseAccountItem)
                .HasForeignKey(c => c.TravelExpensesExpenseAccountId_FK);

            this.Property(m => m.FileName).IsOptional().HasMaxLength(300);
            this.Property(m => m.TypeFile).IsOptional();
            this.Property(m => m.Comments).IsOptional().HasMaxLength(300);
            this.Property(m => m.Amount).IsRequired().HasPrecision(18, 4);
            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
