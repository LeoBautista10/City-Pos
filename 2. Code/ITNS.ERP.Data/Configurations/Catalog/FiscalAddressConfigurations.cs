using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
    public class FiscalAddressConfigurations : EntityTypeConfiguration<FiscalAddress>
    {

        public FiscalAddressConfigurations()
        {
            this.ToTable("Tb_Cat_FiscalAddress");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
               ,
                m.RFC
            }).IsUnique();
            this.Property(u => u.RFC).IsRequired().HasMaxLength(15);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.FiscalAddress)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.FiscalAddress)
                .HasForeignKey(m => m.Cat_CityId_FK);


            this.Property(c => c.LegalName).IsOptional().HasMaxLength(300);
            this.Property(c => c.Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsOptional().HasMaxLength(10);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }


    }
}
