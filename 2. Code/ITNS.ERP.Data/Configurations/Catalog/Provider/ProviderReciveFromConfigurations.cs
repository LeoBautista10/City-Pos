using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ProviderReciveFromConfigurations : EntityTypeConfiguration<ProviderReciveFrom>
    {
        public ProviderReciveFromConfigurations()
        {
            this.ToTable("Tb_Cat_ProviderReciveFrom");
            this.HasKey(m => m.Id);


            this.HasRequired(m => m.Provider)
                .WithMany(m => m.ProviderReciveFrom)
                .HasForeignKey(m => m.Cat_ProviderId_FK);

            this.HasRequired(m => m.City)
                .WithMany(m => m.ProviderReciveFrom)
                .HasForeignKey(m => m.Cat_CityId_FK);


            this.Property(c => c.Street).IsRequired().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsRequired().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsRequired().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsRequired().HasMaxLength(10);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
