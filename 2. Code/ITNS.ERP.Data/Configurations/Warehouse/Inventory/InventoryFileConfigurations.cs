using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryFileConfigurations : EntityTypeConfiguration<InventoryFile>
    {
        public InventoryFileConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.InventoryFile)
                .HasForeignKey(a => a.InventoryId_FK);


            this.Property(c => c.Name).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
