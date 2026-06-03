using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSPayJoyBalanceItemsConfigurations: EntityTypeConfiguration<SA_POSPayJoyBalanceItems>
    {
        public SA_POSPayJoyBalanceItemsConfigurations()
        {
            this.ToTable("Tb_SA_POSPayJoyBalanceItems");
            this.HasKey(m => m.Id);

            this.HasIndex(a => new { a.MerchantName, a.Imei, a.TransactionType });
            

            this.HasRequired(a => a.SA_POSPayJoyBalance)
              .WithMany(a => a.SA_POSPayJoyBalanceItems)
              .HasForeignKey(a => a.SA_POSPayJoyBalanceId_FK);


            this.HasOptional(a => a.SA_POS)
                  .WithMany(a => a.SA_POSPayJoyBalanceItems)
                  .HasForeignKey(a => a.SA_POSId_FK);
            

            this.HasOptional(a => a.SA_POSItems)
                  .WithMany(a => a.SA_POSPayJoyBalanceItems)
                  .HasForeignKey(a => a.SA_POSItemId_FK);

            this.HasOptional(a => a.Article)
                  .WithMany(a => a.SA_POSPayJoyBalanceItems)
                  .HasForeignKey(a => a.Cat_ItemId_FK);

            this.HasOptional(a => a.Warehouse)
                 .WithMany(a => a.SA_POSPayJoyBalanceItems)
                 .HasForeignKey(a => a.WHS_BranchOfficeId_FK);



            this.HasOptional(a => a.DeviceFound_Warehouse)
                 .WithMany(a => a.SA_POSPayJoyBalanceItems_DeviceFound)
                 .HasForeignKey(a => a.DeviceFoundIn_WHS_BranchId_FK);


            this.Property(c => c.TransactionTime).IsRequired();
            this.Property(c => c.MerchantName).HasMaxLength(50).IsRequired();
            this.Property(c => c.Device).HasMaxLength(10).IsRequired();
            this.Property(c => c.TransactionType).HasMaxLength(30).IsRequired();
            this.Property(c => c.DeviceFamily).HasMaxLength(50).IsRequired();
            this.Property(c => c.DeviceModel).HasMaxLength(50).IsRequired();
            this.Property(c => c.Imei).HasMaxLength(20).IsRequired();
            this.Property(c => c.SalesClerkId).HasMaxLength(10).IsRequired();
            this.Property(c => c.SalesClerkName).HasMaxLength(100).IsRequired();
            this.Property(c => c.Months).IsRequired();
            this.Property(c => c.FinanceProduct).IsRequired().HasMaxLength(30);
            this.Property(c => c.OwedByPayJoy).IsRequired().HasPrecision(18,2);
            this.Property(c => c.OwedByCitycellMX).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.Status).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
