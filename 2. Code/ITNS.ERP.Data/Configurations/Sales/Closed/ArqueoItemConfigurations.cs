using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArqueoItemConfigurations : EntityTypeConfiguration<ArqueoItem>
    {
        public ArqueoItemConfigurations()
        {
            this.ToTable("Tb_POS_ArqueoItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Arqueos)
                .WithMany(a => a.ArqueoItem)
                .HasForeignKey(a => a.POS_ArqueosId_FK);


            this.HasRequired(a => a.RetailPaymentMethod)
                .WithMany(a => a.ArqueoItem)
                .HasForeignKey(a => a.Cat_RetailPaymentMethodId_FK);

            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalSystem).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}