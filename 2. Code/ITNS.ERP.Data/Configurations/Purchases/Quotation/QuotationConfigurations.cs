
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class QuotationConfigurations : EntityTypeConfiguration<Quotation>
    {
        public QuotationConfigurations()
        {
            this.ToTable("Tb_Qtn_Quotation");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
                ,m.Direct
            });

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Quotation)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PurchaseStatus)
               .WithMany(a => a.Quotation)
               .HasForeignKey(a => a.Sys_PurchaseStatusId_FK);

            this.HasRequired(a => a.Group)
                .WithMany(a => a.Quotation)
                .HasForeignKey(a => a.Cat_GroupId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.Quotation)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Quotation)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.ExpirationDate).IsRequired();
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);
            this.Property(u => u.Direct).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}