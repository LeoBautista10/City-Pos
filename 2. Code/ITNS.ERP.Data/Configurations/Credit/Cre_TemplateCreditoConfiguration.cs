using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_TemplateCreditoConfiguration : EntityTypeConfiguration<CreTemplateCredito>
    {
        public Cre_TemplateCreditoConfiguration()
        {
            this.ToTable("Tb_Cre_TemplateCredito");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.CompanyId_FK
  ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
            .WithMany(a => a.TemplatesCredito)
            .HasForeignKey(a => a.CompanyId_FK);


            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Enganche).IsOptional();
            this.Property(u => u.Interes).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
