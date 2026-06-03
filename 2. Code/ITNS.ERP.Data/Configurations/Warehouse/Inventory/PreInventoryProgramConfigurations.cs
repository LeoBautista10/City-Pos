using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PreInventoryProgramConfigurations : EntityTypeConfiguration<PreInventoryProgram>
    {
        public PreInventoryProgramConfigurations()
        {
            this.ToTable("Tb_Inv_PreInventoryProgram");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Warehouse)
              .WithMany(a => a.PreInventoryProgram)
              .HasForeignKey(a => a.WHS_WarehouseId_FK);

           

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Week).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
