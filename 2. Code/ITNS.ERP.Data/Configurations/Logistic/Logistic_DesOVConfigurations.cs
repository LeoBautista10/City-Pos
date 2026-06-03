using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Logistic_DesOVConfigurations : EntityTypeConfiguration<Logistic_DesOV>
    {
        public Logistic_DesOVConfigurations()
        {
            this.ToTable("Tb_LO_DesOV");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Logistic_Destiny)
              .WithMany(a => a.Logistic_DesOV)
              .HasForeignKey(a => a.Logistic_DestinyId_FK);

            this.HasRequired(a => a.Sale)
              .WithMany(a => a.Logistic_DesOV)
              .HasForeignKey(a => a.SA_SaleId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}