using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class TravelExpensesLogConfigurations : EntityTypeConfiguration<TravelExpensesLog>
    {
        public TravelExpensesLogConfigurations()
        {
            this.ToTable("Tb_TravelExpensesLog");
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.TravelExpenses)
                .WithMany(c => c.TravelExpensesLog)
                .HasForeignKey(c => c.TravelExpensesId_FK);

            this.HasRequired(s => s.User)
                .WithMany(c => c.TravelExpensesLog)
                .HasForeignKey(c => c.Created_User);

            this.Property(c => c.EntryStatus).IsOptional();
            this.Property(c => c.ExitStatus).IsRequired();
            this.Property(c => c.Comments).IsOptional().HasMaxLength(300);
            this.Property(c => c.AverageTime).IsRequired().HasPrecision(18, 2);

            
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
