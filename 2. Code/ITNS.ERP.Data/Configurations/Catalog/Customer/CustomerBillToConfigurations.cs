
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CustomerBillToConfigurations : EntityTypeConfiguration<CustomerBillTo>
    {
        public CustomerBillToConfigurations()
        {
            this.ToTable("Tb_Cat_CustomerBillTo");
            this.HasKey(m => m.Cat_CustomerId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.CustomerBillTo)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.Property(c => c.LegalName).IsOptional().HasMaxLength(300);
            this.Property(c => c.Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsOptional().HasMaxLength(10);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}