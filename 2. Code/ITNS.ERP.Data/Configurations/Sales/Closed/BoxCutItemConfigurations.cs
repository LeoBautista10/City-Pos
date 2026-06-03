using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BoxCutItemConfigurations : EntityTypeConfiguration<BoxCutItem>
    {
        public BoxCutItemConfigurations()
        {
            this.ToTable("Tb_POS_BoxCutItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.BoxCut)
                .WithMany(a => a.BoxCutItem)
                .HasForeignKey(a => a.POS_BoxCutId_FK);


            this.HasRequired(a => a.RetailPaymentMethod)
                .WithMany(a => a.BoxCutItem)
                .HasForeignKey(a => a.Cat_RetailPaymentMethodId_FK);
             
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6); 
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalSystem).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Concilation).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ItsConcilation).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}