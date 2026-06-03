
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class TypeInventoryConfigurations : EntityTypeConfiguration<TypeInventory>
    {
        public TypeInventoryConfigurations()
        {
            this.ToTable("Tb_Sys_TypeInventory");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(m => m.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}