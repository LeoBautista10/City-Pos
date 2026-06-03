using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_CenterCostExpConfiguration : EntityTypeConfiguration<Kpi_CenterCostExp>
    {
        public Kpi_CenterCostExpConfiguration()
        {
            this.ToTable("Tb_Kpi_CenterCostExp");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Department)
           .WithMany(a => a.Kpi_CenterCostExp)
           .HasForeignKey(a => a.Cat_DepId_FK);

            this.HasRequired(a => a.Account)
           .WithMany(a => a.Kpi_CenterCostExp)
           .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(a => a.PPInvoice)
           .WithMany(a => a.Kpi_CenterCostExp)
           .HasForeignKey(a => a.PPInvoiceId_FK);

            this.HasOptional(a => a.User)
           .WithMany(a => a.Kpi_CenterCostExp)
           .HasForeignKey(a => a.UserId_FK);

            this.HasOptional(a => a.BankTransaction)
           .WithMany(a => a.Kpi_CenterCostExp)
           .HasForeignKey(a => a.BK_BankTransactionId_FK);

            this.HasRequired(a => a.UserCreate)
           .WithMany(a => a.Kpi_CenterCostExpCreate)
           .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Comment).IsOptional();
            this.Property(u => u.PolicyFolio).IsOptional();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
