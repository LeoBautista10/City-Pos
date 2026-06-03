using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class TravelExpensesReservationFilesConfigurations: EntityTypeConfiguration<TravelExpensesReservationFiles>
    {
        public TravelExpensesReservationFilesConfigurations()
        {
            this.ToTable("Tb_TravelExpensesReservationFiles");
            this.HasKey(a => a.Id);

            this.HasRequired(m => m.TravelExpenses)
                .WithMany(m => m.TravelExpensesReservationFiles)
                .HasForeignKey(m => m.TravelExpensesId_FK);

            this.Property(m => m.FileName).IsRequired().HasMaxLength(250);
            this.Property(m => m.TypeFile).IsRequired();
            this.Property(m => m.Comments).IsOptional().HasMaxLength(250);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
