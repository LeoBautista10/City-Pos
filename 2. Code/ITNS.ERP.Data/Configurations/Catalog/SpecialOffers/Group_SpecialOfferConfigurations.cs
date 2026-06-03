using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class Group_SpecialOfferConfigurations: EntityTypeConfiguration<Group_SpecialOffer>
    {
        public Group_SpecialOfferConfigurations()
        {
            this.ToTable("Tb_Cat_Group_SpecialOffer");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Code
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Group_SpecialOffer)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(u => u.IsItAGiftGroup).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
