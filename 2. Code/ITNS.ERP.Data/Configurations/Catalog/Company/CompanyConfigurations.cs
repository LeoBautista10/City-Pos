
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyConfigurations : EntityTypeConfiguration<Company>
    {
        public CompanyConfigurations()
        {
            this.ToTable("Tb_Cat_Company");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.HasRequired(m => m.City)
                .WithMany(m => m.Company)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.HasOptional(m => m.CompanyStartFolio)
                .WithRequired(m => m.Company);

            this.HasOptional(m => m.CompanySystemAlteration)
                .WithRequired(m => m.Company);

            this.HasOptional(m => m.CompanyAuthorizationRange)
                .WithRequired(m => m.Company);

            this.HasOptional(m => m.CompanyConfigAccount)
                .WithRequired(m => m.Company);

            this.HasOptional(m => m.CompanyConfigPOS)
                .WithRequired(m => m.Company);

            this.HasOptional(m => m.SAT_TaxRegime)
       .WithMany(m => m.Company)
       .HasForeignKey(m => m.SAT_TaxRegimeId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.RFC).IsRequired().HasMaxLength(15);
            this.Property(u => u.LegalName).IsRequired().HasMaxLength(300);
            this.Property(u => u.FolioImmex).IsRequired().HasMaxLength(120);
            this.Property(u => u.Prefix).IsRequired().HasMaxLength(5);
            this.Property(c => c.Street).IsRequired().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsRequired().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsRequired().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsRequired().HasMaxLength(10);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(u => u.PolicyClass).IsRequired();
            this.Property(u => u.InvoicePDF).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(a => a.HeaderBackGroundColor).IsOptional().HasMaxLength(50);
            this.Property(a => a.HomeIconForeColor).IsOptional().HasMaxLength(50);
            this.Property(a => a.HomeIconSectionBackGroundColor).IsOptional().HasMaxLength(50);
            this.Property(a => a.OptionsBackGroundColor).IsOptional().HasMaxLength(50);
            this.Property(a => a.BodyBackgroundColor).IsOptional().HasMaxLength(50);


            this.Property(a => a.PasswordSAT).IsOptional().HasMaxLength(300);
            this.Property(a => a.UserNamePac).IsOptional().HasMaxLength(300);
            this.Property(a => a.UserPasswordPac).IsOptional().HasMaxLength(300);
            this.Property(a => a.FileName_Cer).IsOptional().HasMaxLength(50);
            this.Property(a => a.FileName_Key).IsOptional().HasMaxLength(50);

            this.Property(a => a.LogoUrl).IsOptional().HasMaxLength(300);
            this.Property(a => a.ColorPDF).IsOptional().HasMaxLength(50);

            this.Property(a => a.Compaqi_Key).IsOptional().HasMaxLength(50);
            this.Property(a => a.Ticket_Key).IsOptional().HasMaxLength(50);

          

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
