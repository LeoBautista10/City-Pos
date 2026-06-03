using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProviderGroupConfigurations : EntityTypeConfiguration<ProviderGroup>
    {
        public ProviderGroupConfigurations()
        {
            this.ToTable("Tb_Cat_ProviderGroup");
            this.HasKey(m => new
            {
                m.Cat_ProviderId_FK
                ,m.Cat_GroupId_FK
            });

            this.HasRequired(m => m.Provider)
                .WithMany(m => m.ProviderGroup)
                .HasForeignKey(m => m.Cat_ProviderId_FK);

            this.HasRequired(m => m.Group)
                .WithMany(m => m.ProviderGroup)
                .HasForeignKey(m => m.Cat_GroupId_FK);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
        }
    }
}