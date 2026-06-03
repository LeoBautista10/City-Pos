using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PriceListItemsConfigurations : EntityTypeConfiguration<PriceListItems>
    {
        public PriceListItemsConfigurations()
        {
            this.ToTable("Tb_Cat_PriceListItems");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_ItemId_FK,
                m.Cat_PriceListId_FK
            }).IsUnique();

            this.HasRequired(m => m.PriceList)
                .WithMany(m => m.PriceListItems)
                .HasForeignKey(m => m.Cat_PriceListId_FK);

            this.HasRequired(m => m.Article)
                .WithMany(m => m.PriceListItems)
                .HasForeignKey(m => m.Cat_ItemId_FK);

            this.Property(a => a.Price).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
