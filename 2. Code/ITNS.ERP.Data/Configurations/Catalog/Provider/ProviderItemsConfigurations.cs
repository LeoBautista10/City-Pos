using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class ProviderItemsConfigurations : EntityTypeConfiguration<ProviderItems>
    {
        public ProviderItemsConfigurations()
        {
            this.ToTable("Tb_Cat_ProviderItems");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_ItemId_FK
                ,
                m.Cat_ProviderId_FK
            }).IsUnique();

            this.HasRequired(m => m.Article)
                .WithMany(m => m.ProviderItems)
                .HasForeignKey(m => m.Cat_ItemId_FK);

            this.HasRequired(m => m.Provider)
                .WithMany(m => m.ProviderItems)
                .HasForeignKey(m => m.Cat_ProviderId_FK);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
