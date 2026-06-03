using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSItemsConfigurations: EntityTypeConfiguration<SA_POSItems>
    {
        public SA_POSItemsConfigurations()
        {
            this.ToTable("Tb_SA_POSItems");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SA_POS)
                .WithMany(a => a.SA_POSItems)
                .HasForeignKey(a => a.SA_POSId_FK);

            this.HasRequired(a => a.Article)
               .WithMany(a => a.SA_POSItems)
               .HasForeignKey(a => a.Cat_ItemId_FK);


            this.HasOptional(a => a.CellPhoneMinutes)
               .WithMany(a => a.SA_POSItems)
               .HasForeignKey(a => a.Cat_CellPhoneMinutesId_FK);

            this.Property(c => c.Quantity).IsRequired().HasPrecision(18,6);
            this.Property(c => c.UnitPrice).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.SubTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Discount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.WithheldTax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TransferTax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PercentageTransferTax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PercentageWithheldTax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.QuantityReturn).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.TotalReturn).IsOptional().HasPrecision(18, 6);//MXN
            this.Property(c => c.Cancelled).IsRequired();
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(120);
            this.Property(a => a.ItIsAGift).IsRequired();
            this.Property(a => a.AuthorizationCode).IsOptional().HasMaxLength(120);
            this.Property(a => a.AverageCost).IsOptional();
            this.Property(a => a.External_SKU).IsOptional().HasMaxLength(60);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
