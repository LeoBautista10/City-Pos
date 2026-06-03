using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PreInventoryPorgram_InventoryConfigurations : EntityTypeConfiguration<PreInventoryPorgram_Inventory>
    {
        public PreInventoryPorgram_InventoryConfigurations()
        {
            this.ToTable("Tb_Inv_PreInventoryPorgram_Inventory");
            this.HasKey(m => m.Id);


            this.HasRequired(m => m.PreInventoryProgram)
             .WithMany(m => m.PreInventoryPorgram_Inventory)
             .HasForeignKey(m => m.PreInventoryProgramId_Fk);


            this.HasOptional(m => m.Inventory)
             .WithMany(m => m.PreInventoryPorgram_Inventory)
             .HasForeignKey(m => m.InventoryId_Fk);

            this.HasRequired(a => a.PreInventorySchedule)
            .WithMany(a => a.PreInventoryPorgram_Inventory)
            .HasForeignKey(a => a.PreInventory_ScheduleId_Fk);


            this.Property(u => u.IsClosed).IsRequired();
            this.Property(u => u.Comment).IsOptional();
        }
    }
}
