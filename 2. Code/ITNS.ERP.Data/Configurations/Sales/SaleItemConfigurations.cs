
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SaleItemConfigurations : EntityTypeConfiguration<SaleItem>
    {
        public SaleItemConfigurations()
        {
            this.ToTable("Tb_SA_SaleItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Sale)
                .WithMany(a => a.SaleItem)
                .HasForeignKey(a => a.SA_SaleId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.SaleItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.UnitOfMeasure)
                .WithMany(a => a.SaleItem)
                .HasForeignKey(a => a.Cat_UnitOfMeasureId_FK);

            this.Property(c => c.Index).IsRequired();
            this.Property(c => c.Produce).IsRequired();
            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.LastPrice).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.UnitPrice).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Comments).IsOptional().HasMaxLength(300);
            this.Property(c => c.SoldOut).IsOptional();
            this.Property(c => c.Invoiced).IsOptional();
            this.Property(c => c.QuantityPickingList).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.QuantityInvoiced).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RequiredDate).IsRequired();
            this.Property(c => c.FreePrice).IsRequired();
            this.Property(c => c.ZeroRate).IsRequired();
            this.Property(c => c.QuantityCases).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.Deleted).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}