
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Sale_ProjectConceptConfigurations : EntityTypeConfiguration<Sale_ProjectConcept>
    {
        public Sale_ProjectConceptConfigurations()
        {
            this.ToTable("Tb_SA_Sale_ProjectConcept");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Sale)
                .WithMany(a => a.Sale_ProjectConcept)
                .HasForeignKey(a => a.SA_SaleId_FK);

            this.Property(c => c.Index).IsRequired();
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Description).IsOptional().HasMaxLength(600);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}