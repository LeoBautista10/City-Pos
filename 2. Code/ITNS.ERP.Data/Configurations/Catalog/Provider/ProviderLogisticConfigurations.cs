
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProviderLogisticConfigurations : EntityTypeConfiguration<ProviderLogistic>
    {
        public ProviderLogisticConfigurations()
        {
            this.ToTable("Tb_Cat_ProviderLogistic");
            this.HasKey(m => new
            {
                m.Cat_ProviderId_FK
                ,
                m.Cat_TypeLogisticId_FK
            });

            this.HasRequired(m => m.Provider)
                .WithMany(m => m.ProviderLogistic)
                .HasForeignKey(m => m.Cat_ProviderId_FK);

            this.HasRequired(m => m.TypeLogistic)
                .WithMany(m => m.ProviderLogistic)
                .HasForeignKey(m => m.Cat_TypeLogisticId_FK);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
        }
    }
}