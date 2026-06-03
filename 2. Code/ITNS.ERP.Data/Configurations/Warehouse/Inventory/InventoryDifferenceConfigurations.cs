using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryDifferenceConfigurations : EntityTypeConfiguration<InventoryDifference>
    {
        public InventoryDifferenceConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryDifference");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.InventoryDifference)
                .HasForeignKey(a => a.Inv_InventoryId_FK);

            this.HasOptional(a => a.Group)
                .WithMany(a => a.InventoryDifference)
                .HasForeignKey(a => a.GroupId_FK);

            this.HasOptional(a => a.SubGroup)
                .WithMany(a => a.InventoryDifference)
                .HasForeignKey(a => a.SubGroupId_FK);


            this.HasOptional(a => a.Missing)
                .WithMany(a => a.InventoryDifference)
                .HasForeignKey(a => a.Cat_MissingId_FK);


            this.Property(u => u.MissingMoney).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.SpareMoney).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.ToPay).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.TotalCountPices).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Comments).IsOptional().HasMaxLength(350);

            this.HasRequired(a => a.User)
                .WithMany(a => a.InventoryDifference)
                .HasForeignKey(a => a.Created_User);
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
