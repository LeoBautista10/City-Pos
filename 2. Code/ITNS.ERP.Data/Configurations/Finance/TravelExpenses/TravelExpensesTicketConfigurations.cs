
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class TravelExpensesTicketConfigurations : EntityTypeConfiguration<TravelExpensesTickets>
    {
        public TravelExpensesTicketConfigurations()
        {
            this.ToTable("Tb_TravelExpensesTickets");
            this.HasKey(m => new { m.FolioId_FK, m.TravelExpensesId_FK });

            this.HasRequired(m => m.Folios)
                .WithMany(m => m.TravelExpensesTickets)
                .HasForeignKey(m => m.FolioId_FK);

            this.HasRequired(m => m.TravelExpenses)
                .WithMany(m => m.TravelExpensesTickets)
                .HasForeignKey(m => m.TravelExpensesId_FK);


            this.HasRequired(m => m.User)
               .WithMany(m => m.TravelExpensesTickets)
               .HasForeignKey(m => m.Created_User);
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}
