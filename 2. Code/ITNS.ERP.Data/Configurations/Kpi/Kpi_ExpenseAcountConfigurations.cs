using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_ExpenseAcountConfigurations : EntityTypeConfiguration<Kpi_ExpenseAcount>
    {
        public Kpi_ExpenseAcountConfigurations()
        {
            this.ToTable("Tb_Kpi_ExpenseAcount");
            this.HasKey(m => m.Id);

             
            this.HasRequired(a => a.Kpi_ExpensePO)
               .WithMany(a => a.Kpi_ExpenseAcount)
               .HasForeignKey(a => a.Kpi_ExpensePOId_FK);

                    this.HasRequired(a => a.Account)
               .WithMany(a => a.Kpi_ExpenseAcount)
               .HasForeignKey(a => a.AccountId_FK);

            this.Property(u => u.AccountCode).IsRequired();
            this.Property(u => u.Total).IsRequired(); 


            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
